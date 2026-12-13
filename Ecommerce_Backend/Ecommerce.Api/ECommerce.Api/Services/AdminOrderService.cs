
using ECommerce.Api.DTOs.AdminOrder;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class AdminOrderService : IAdminOrderService
{
    private readonly IAdminOrderRepository _adminOrderRepository;

    private static readonly Dictionary<string, string[]> AllowedTransitions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Pending"] = ["Paid", "Cancelled"],
            ["Paid"] = ["Processing", "Cancelled"],
            ["Processing"] = ["Shipped"],
            ["Shipped"] = ["Delivered"],
            ["Delivered"] = [],
            ["Cancelled"] = []
        };

    public AdminOrderService(IAdminOrderRepository adminOrderRepository)
    {
        _adminOrderRepository = adminOrderRepository;
    }

    public async Task<List<AdminOrderResponseDto>> GetAllOrdersAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var orders = await _adminOrderRepository.GetAllOrdersAsync(
            status,
            cancellationToken);

        return orders.Select(order => new AdminOrderResponseDto
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            CustomerName = order.User?.Name ?? string.Empty,
            CustomerEmail = order.User?.Email ?? string.Empty,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            PaymentMethod = order.Payments.FirstOrDefault()?.PaymentMethod
                ?? string.Empty,
            PaymentStatus = order.Payments.FirstOrDefault()?.PaymentStatus
                ?? string.Empty
        }).ToList();
    }

    public async Task<AdminOrderDetailsDto?> GetOrderDetailsAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        var order = await _adminOrderRepository.GetOrderDetailsAsync(
            orderId,
            cancellationToken);

        if (order == null)
            return null;

        var payment = order.Payments.FirstOrDefault();

        return new AdminOrderDetailsDto
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            CustomerName = order.User?.Name ?? string.Empty,
            CustomerEmail = order.User?.Email ?? string.Empty,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            DeliveryAddress = order.DeliveryAddress,
            PaymentMethod = payment?.PaymentMethod ?? string.Empty,
            PaymentStatus = payment?.PaymentStatus ?? string.Empty,
            Items = order.OrderItems.Select(item => new AdminOrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.Product?.ProductName ?? string.Empty,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Subtotal = item.UnitPrice * item.Quantity
            }).ToList()
        };
    }

    public async Task<bool> UpdateOrderStatusAsync(
        int orderId,
        UpdateOrderStatusDto request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.OrderStatus))
            throw new ArgumentException("Order status is required.");

        var newStatus = request.OrderStatus.Trim();

        if (!AllowedTransitions.ContainsKey(newStatus))
            throw new ArgumentException("Invalid order status.");

        var order = await _adminOrderRepository.GetOrderDetailsAsync(
            orderId,
            cancellationToken);

        if (order == null)
            return false;

        if (!AllowedTransitions.TryGetValue(order.OrderStatus, out var allowedStatuses)
            || !allowedStatuses.Contains(newStatus, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Order cannot be changed from {order.OrderStatus} to {newStatus}.");
        }

        // Cancellation must use the existing cancellation workflow.
        // This prevents stock from being restored twice.
        if (newStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Use the order cancellation workflow to cancel an order.");
        }

        return await _adminOrderRepository.UpdateOrderStatusAsync(
            order,
            newStatus,
            cancellationToken);
    }
}
