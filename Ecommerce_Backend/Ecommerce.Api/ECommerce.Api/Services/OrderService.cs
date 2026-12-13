
using ECommerce.Api.DTOs.Order;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    // ==========================================
    // CHECKOUT AND ORDER PLACEMENT
    // ==========================================

    public async Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request,
        CancellationToken cancellationToken)
    {
        if (userId <= 0)
            throw new UnauthorizedAccessException("Invalid customer.");

        if (string.IsNullOrWhiteSpace(request.DeliveryAddress))
            throw new InvalidOperationException("Delivery address is required.");

        if (string.IsNullOrWhiteSpace(request.PaymentMethod))
            throw new InvalidOperationException("Payment method is required.");

        await _orderRepository.BeginTransactionAsync(cancellationToken);

        try
        {
            var cart = await _orderRepository.GetCartWithItemsAsync(
                userId, cancellationToken);

            if (cart == null || !cart.CartItems.Any())
                throw new InvalidOperationException("Your shopping cart is empty.");

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var cartItem in cart.CartItems)
            {
                var product = cartItem.Product;

                if (product == null || !product.IsActive)
                    throw new InvalidOperationException(
                        "A product in your cart is unavailable.");

                if (cartItem.Quantity <= 0)
                    throw new InvalidOperationException("Invalid product quantity.");

                var inventory =
                    await _orderRepository.GetInventoryByProductIdAsync(
                        cartItem.ProductId, cancellationToken);

                if (inventory == null ||
                    inventory.AvailableStock < cartItem.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {product.ProductName}.");
                }

                var orderItem = new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = product.Price,
                    Product = product
                };

                orderItems.Add(orderItem);
                totalAmount += product.Price * cartItem.Quantity;
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = "Paid",
                DeliveryAddress = request.DeliveryAddress.Trim(),
                OrderItems = orderItems
            };

            await _orderRepository.AddOrderAsync(order, cancellationToken);
            await _orderRepository.SaveChangesAsync(cancellationToken);

            foreach (var cartItem in cart.CartItems)
            {
                var stockUpdated =
                    await _orderRepository.TryReduceInventoryAsync(
                        cartItem.ProductId,
                        cartItem.Quantity,
                        cancellationToken);

                if (!stockUpdated)
                    throw new InvalidOperationException(
                        "Inventory changed during checkout. Please try again.");
            }

            var payment = new Payment
            {
                OrderId = order.OrderId,
                PaymentMethod = request.PaymentMethod.Trim(),
                Amount = totalAmount,
                PaymentStatus = "Success",
                PaidAt = DateTime.UtcNow
            };

            await _orderRepository.AddPaymentAsync(payment, cancellationToken);

            await _orderRepository.ClearCartAsync(cart, cancellationToken);
            await _orderRepository.SaveChangesAsync(cancellationToken);

            await _orderRepository.CommitTransactionAsync(cancellationToken);

            return new OrderResponseDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                DeliveryAddress = order.DeliveryAddress,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatus = payment.PaymentStatus,
                Items = order.OrderItems.Select(item =>
                    new OrderItemResponseDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product!.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Subtotal = item.UnitPrice * item.Quantity
                    }).ToList()
            };
        }
        catch
        {
            await _orderRepository.RollbackTransactionAsync(
                CancellationToken.None);
            throw;
        }
    }

    // ==========================================
    // ORDER HISTORY
    // ==========================================

    public async Task<List<OrderResponseDto>> GetOrderHistoryAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        if (userId <= 0)
            throw new UnauthorizedAccessException("Invalid customer.");

        var orders = await _orderRepository.GetOrderHistoryAsync(
            userId, cancellationToken);

        return orders.Select(MapOrderToResponse).ToList();
    }

    // ==========================================
    // ORDER DETAILS
    // ==========================================

    public async Task<OrderResponseDto?> GetOrderDetailsAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken)
    {
        if (userId <= 0)
            throw new UnauthorizedAccessException("Invalid customer.");

        if (orderId <= 0)
            throw new InvalidOperationException("Invalid order ID.");

        var order = await _orderRepository.GetOrderDetailsAsync(
            userId, orderId, cancellationToken);

        if (order == null)
            return null;

        return MapOrderToResponse(order);
    }

    // ==========================================
    // ORDER CANCELLATION
    // ==========================================

    public async Task<bool> CancelOrderAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken)
    {
        if (userId <= 0)
            throw new UnauthorizedAccessException("Invalid customer.");

        if (orderId <= 0)
            throw new InvalidOperationException("Invalid order ID.");

        await _orderRepository.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1. Retrieve the customer's order.
            var order = await _orderRepository.GetOrderForCancellationAsync(
                userId, orderId, cancellationToken);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            // 2. Validate cancellation eligibility.
            if (order.OrderStatus != "Pending" &&
                order.OrderStatus != "Paid")
            {
                throw new InvalidOperationException(
                    "This order cannot be cancelled.");
            }

            // 3. Change status conditionally to prevent duplicate cancellation.
            var cancelled = await _orderRepository.TryCancelOrderAsync(
                userId, orderId, cancellationToken);

            if (!cancelled)
            {
                throw new InvalidOperationException(
                    "This order has already been cancelled or is no longer eligible.");
            }

            // 4. Restore the stock for each order item.
            foreach (var item in order.OrderItems)
            {
                var restored = await _orderRepository.RestoreInventoryAsync(
                    item.ProductId,
                    item.Quantity,
                    cancellationToken);

                if (!restored)
                {
                    throw new InvalidOperationException(
                        $"Unable to restore stock for product {item.ProductId}.");
                }
            }

            // 5. Update the tracked order status.
            order.OrderStatus = "Cancelled";

            // 6. Simulate a refund for successful payments.
            foreach (var payment in order.Payments)
            {
                if (payment.PaymentStatus == "Success")
                {
                    payment.PaymentStatus = "Refunded";
                }
            }

            // 7. Save payment changes and commit all operations.
            await _orderRepository.SaveChangesAsync(cancellationToken);

            await _orderRepository.CommitTransactionAsync(cancellationToken);

            return true;
        }
        catch
        {
            await _orderRepository.RollbackTransactionAsync(
                CancellationToken.None);
            throw;
        }
    }

    // ==========================================
    // ORDER RESPONSE MAPPING
    // ==========================================

    private static OrderResponseDto MapOrderToResponse(Order order)
    {
        var payment = order.Payments.FirstOrDefault();

        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            DeliveryAddress = order.DeliveryAddress,
            PaymentMethod = payment?.PaymentMethod ?? string.Empty,
            PaymentStatus = payment?.PaymentStatus ?? string.Empty,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product?.ProductName ?? string.Empty,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.UnitPrice * item.Quantity
                }).ToList()
        };
    }
}
