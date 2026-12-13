
using System.Linq;
using ECommerce.Api.DTOs.Order;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class OrderServiceTests
{
    // Common test data
    private static Product CreateProduct()
    {
        return new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Description = "Test Laptop",
            Price = 50000,
            CategoryId = 1,
            IsActive = true
        };
    }

    private static Cart CreateCart(Product product, int quantity = 2)
    {
        var cart = new Cart
        {
            CartId = 10,
            UserId = 1,
            CartItems = new List<CartItem>()
        };

        cart.CartItems.Add(new CartItem
        {
            CartItemId = 1,
            CartId = 10,
            ProductId = product.ProductId,
            Quantity = quantity,
            Product = product
        });

        return cart;
    }

    private static CheckoutRequestDto CreateCheckoutRequest()
    {
        return new CheckoutRequestDto
        {
            DeliveryAddress = "Chennai, Tamil Nadu",
            PaymentMethod = "COD"
        };
    }

    private static Order CreateOrder(
        int orderId = 100,
        int userId = 1,
        string productName = "Laptop")
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = productName,
            Price = 50000,
            CategoryId = 1,
            IsActive = true
        };

        return new Order
        {
            OrderId = orderId,
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 100000,
            OrderStatus = "Paid",
            DeliveryAddress = "Chennai, Tamil Nadu",

            OrderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    OrderItemId = 1,
                    OrderId = orderId,
                    ProductId = 1,
                    Quantity = 2,
                    UnitPrice = 50000,
                    Product = product
                }
            },

            Payments = new List<Payment>
            {
                new Payment
                {
                    PaymentId = 1,
                    OrderId = orderId,
                    PaymentMethod = "COD",
                    Amount = 100000,
                    PaymentStatus = "Success",
                    PaidAt = DateTime.UtcNow
                }
            }
        };
    }

    private static Mock<IOrderRepository> CreateSuccessfulRepository(
        Cart cart,
        Inventory inventory)
    {
        var mock = new Mock<IOrderRepository>();

        mock.Setup(r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mock.Setup(r => r.GetInventoryByProductIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inventory);

        mock.Setup(r => r.TryReduceInventoryAsync(
                1, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        mock.Setup(r => r.AddOrderAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) =>
                order.OrderId = 100)
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.AddPaymentAsync(
                It.IsAny<Payment>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.ClearCartAsync(
                cart, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.CommitTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        return mock;
    }

    private static Mock<IOrderRepository> CreateCancellationRepository(
        Order order,
        bool cancellationSuccessful = true,
        bool inventoryRestorationSuccessful = true)
    {
        var mock = new Mock<IOrderRepository>();

        mock.Setup(r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.GetOrderForCancellationAsync(
                order.UserId,
                order.OrderId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        mock.Setup(r => r.TryCancelOrderAsync(
                order.UserId,
                order.OrderId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cancellationSuccessful);

        mock.Setup(r => r.RestoreInventoryAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(inventoryRestorationSuccessful);

        mock.Setup(r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.CommitTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        return mock;
    }

    // TEST 1: Successful checkout
    [Fact]
    public async Task CheckoutAsync_ShouldCreateOrder_WhenCartAndStockAreAvailable()
    {
        var product = CreateProduct();
        var cart = CreateCart(product);

        var inventory = new Inventory
        {
            InventoryId = 1,
            ProductId = 1,
            AvailableStock = 10,
            ReorderLevel = 2
        };

        var mockRepository = CreateSuccessfulRepository(cart, inventory);
        var service = new OrderService(mockRepository.Object);

        Payment? createdPayment = null;

        mockRepository
            .Setup(r => r.AddPaymentAsync(
                It.IsAny<Payment>(),
                It.IsAny<CancellationToken>()))
            .Callback<Payment, CancellationToken>((payment, _) =>
                createdPayment = payment)
            .Returns(Task.CompletedTask);

        var result = await service.CheckoutAsync(
            1, CreateCheckoutRequest(), CancellationToken.None);

        Assert.Equal(100, result.OrderId);
        Assert.Equal(100000m, result.TotalAmount);
        Assert.Equal("Paid", result.OrderStatus);
        Assert.Equal("Chennai, Tamil Nadu", result.DeliveryAddress);
        Assert.Equal("COD", result.PaymentMethod);
        Assert.Equal("Success", result.PaymentStatus);

        Assert.Single(result.Items);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(50000m, result.Items[0].UnitPrice);
        Assert.Equal(100000m, result.Items[0].Subtotal);

        mockRepository.Verify(r => r.TryReduceInventoryAsync(
            1, 2, It.IsAny<CancellationToken>()), Times.Once);

        Assert.NotNull(createdPayment);
        Assert.Equal(100, createdPayment.OrderId);
        Assert.Equal(100000m, createdPayment.Amount);
        Assert.Equal("COD", createdPayment.PaymentMethod);
        Assert.Equal("Success", createdPayment.PaymentStatus);

        mockRepository.Verify(r => r.CommitTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.ClearCartAsync(
            cart, It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 2: Empty cart
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenCartIsEmpty()
    {
        var emptyCart = new Cart
        {
            CartId = 10,
            UserId = 1,
            CartItems = new List<CartItem>()
        };

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        mockRepository.Setup(r => r.GetCartWithItemsAsync(
            1, It.IsAny<CancellationToken>())).ReturnsAsync(emptyCart);

        mockRepository.Setup(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1, CreateCheckoutRequest(), CancellationToken.None));

        Assert.Equal("Your shopping cart is empty.", exception.Message);

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.AddOrderAsync(
            It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 3: Insufficient stock
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenStockIsInsufficient()
    {
        var product = CreateProduct();
        var cart = CreateCart(product);

        var inventory = new Inventory
        {
            InventoryId = 1,
            ProductId = 1,
            AvailableStock = 1,
            ReorderLevel = 2
        };

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        mockRepository.Setup(r => r.GetCartWithItemsAsync(
            1, It.IsAny<CancellationToken>())).ReturnsAsync(cart);

        mockRepository.Setup(r => r.GetInventoryByProductIdAsync(
            1, It.IsAny<CancellationToken>())).ReturnsAsync(inventory);

        mockRepository.Setup(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1, CreateCheckoutRequest(), CancellationToken.None));

        Assert.Equal("Insufficient stock for Laptop.", exception.Message);
        Assert.Equal(1, inventory.AvailableStock);

        mockRepository.Verify(r => r.AddOrderAsync(
            It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 4: Invalid customer ID
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenUserIdIsInvalid()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CheckoutAsync(
                0, CreateCheckoutRequest(), CancellationToken.None));

        Assert.Equal("Invalid customer.", exception.Message);

        mockRepository.Verify(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 5: Missing delivery address
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenDeliveryAddressIsEmpty()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        var request = CreateCheckoutRequest();
        request.DeliveryAddress = " ";

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1, request, CancellationToken.None));

        Assert.Equal("Delivery address is required.", exception.Message);

        mockRepository.Verify(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 6: Missing payment method
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenPaymentMethodIsEmpty()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        var request = CreateCheckoutRequest();
        request.PaymentMethod = " ";

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1, request, CancellationToken.None));

        Assert.Equal("Payment method is required.", exception.Message);

        mockRepository.Verify(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 7: Inactive product
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenProductIsInactive()
    {
        var product = CreateProduct();
        product.IsActive = false;

        var cart = CreateCart(product);
        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        mockRepository.Setup(r => r.GetCartWithItemsAsync(
            1, It.IsAny<CancellationToken>())).ReturnsAsync(cart);

        mockRepository.Setup(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1, CreateCheckoutRequest(), CancellationToken.None));

        Assert.Equal(
            "A product in your cart is unavailable.",
            exception.Message);

        mockRepository.Verify(r => r.AddOrderAsync(
            It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 8: Invalid quantity
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenQuantityIsInvalid()
    {
        var product = CreateProduct();
        var cart = CreateCart(product, 0);
        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        mockRepository.Setup(r => r.GetCartWithItemsAsync(
            1, It.IsAny<CancellationToken>())).ReturnsAsync(cart);

        mockRepository.Setup(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1, CreateCheckoutRequest(), CancellationToken.None));

        Assert.Equal("Invalid product quantity.", exception.Message);

        mockRepository.Verify(r => r.AddOrderAsync(
            It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 9: Atomic inventory reduction fails
    [Fact]
    public async Task CheckoutAsync_ShouldRollback_WhenAtomicStockReductionFails()
    {
        var product = CreateProduct();
        var cart = CreateCart(product);

        var inventory = new Inventory
        {
            InventoryId = 1,
            ProductId = 1,
            AvailableStock = 10,
            ReorderLevel = 2
        };

        var mockRepository = CreateSuccessfulRepository(cart, inventory);

        mockRepository.Setup(r => r.TryReduceInventoryAsync(
            1, 2, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1, CreateCheckoutRequest(), CancellationToken.None));

        Assert.Equal(
            "Inventory changed during checkout. Please try again.",
            exception.Message);

        mockRepository.Verify(r => r.AddOrderAsync(
            It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.TryReduceInventoryAsync(
            1, 2, It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.AddPaymentAsync(
            It.IsAny<Payment>(), It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.ClearCartAsync(
            cart, It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.CommitTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 10: Get customer order history
    [Fact]
    public async Task GetOrderHistoryAsync_ShouldReturnCustomerOrders()
    {
        var orders = new List<Order>
        {
            CreateOrder(101, 1, "Laptop"),
            CreateOrder(102, 1, "Laptop")
        };

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.GetOrderHistoryAsync(
            1, It.IsAny<CancellationToken>())).ReturnsAsync(orders);

        var service = new OrderService(mockRepository.Object);

        var result = await service.GetOrderHistoryAsync(
            1, CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Equal(101, result[0].OrderId);
        Assert.Equal(102, result[1].OrderId);
        Assert.Equal(100000m, result[0].TotalAmount);
        Assert.Equal("Paid", result[0].OrderStatus);
        Assert.Equal("COD", result[0].PaymentMethod);
        Assert.Equal("Success", result[0].PaymentStatus);

        mockRepository.Verify(r => r.GetOrderHistoryAsync(
            1, It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 11: Empty order history
    [Fact]
    public async Task GetOrderHistoryAsync_ShouldReturnEmptyList_WhenCustomerHasNoOrders()
    {
        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.GetOrderHistoryAsync(
            1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order>());

        var service = new OrderService(mockRepository.Object);

        var result = await service.GetOrderHistoryAsync(
            1, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    // TEST 12: Invalid customer in order history
    [Fact]
    public async Task GetOrderHistoryAsync_ShouldThrowException_WhenUserIdIsInvalid()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.GetOrderHistoryAsync(0, CancellationToken.None));

        mockRepository.Verify(r => r.GetOrderHistoryAsync(
            It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 13: Get specific order details
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldReturnOrder_WhenOrderExists()
    {
        var order = CreateOrder(100, 1);
        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            1, 100, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        var service = new OrderService(mockRepository.Object);

        var result = await service.GetOrderDetailsAsync(
            1, 100, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(100, result.OrderId);
        Assert.Single(result.Items);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(50000m, result.Items[0].UnitPrice);
        Assert.Equal(100000m, result.Items[0].Subtotal);
        Assert.Equal("COD", result.PaymentMethod);
        Assert.Equal("Success", result.PaymentStatus);

        mockRepository.Verify(r => r.GetOrderDetailsAsync(
            1, 100, It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 14: Order does not exist or does not belong to customer
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldReturnNull_WhenOrderIsNotFound()
    {
        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            1, 999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var service = new OrderService(mockRepository.Object);

        var result = await service.GetOrderDetailsAsync(
            1, 999, CancellationToken.None);

        Assert.Null(result);
    }

    // TEST 15: Invalid customer in order details
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldThrowException_WhenUserIdIsInvalid()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.GetOrderDetailsAsync(0, 100, CancellationToken.None));

        mockRepository.Verify(r => r.GetOrderDetailsAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 16: Invalid order ID
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldThrowException_WhenOrderIdIsInvalid()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetOrderDetailsAsync(1, 0, CancellationToken.None));

        Assert.Equal("Invalid order ID.", exception.Message);

        mockRepository.Verify(r => r.GetOrderDetailsAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 17: Successfully cancel a Paid order
    [Fact]
    public async Task CancelOrderAsync_ShouldCancelPaidOrder_AndRefundPayment()
    {
        var order = CreateOrder();
        var mockRepository = CreateCancellationRepository(order);
        var service = new OrderService(mockRepository.Object);

        var result = await service.CancelOrderAsync(
            1, 100, CancellationToken.None);

        Assert.True(result);
        Assert.Equal("Cancelled", order.OrderStatus);
        Assert.Equal("Refunded", order.Payments.First().PaymentStatus);

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            1, 2, It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.TryCancelOrderAsync(
            1, 100, It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.CommitTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 18: Successfully cancel a Pending order
    [Fact]
    public async Task CancelOrderAsync_ShouldCancelPendingOrder_AndRestoreStock()
    {
        var order = CreateOrder();
        order.OrderStatus = "Pending";
        order.Payments.First().PaymentStatus = "Pending";

        var mockRepository = CreateCancellationRepository(order);
        var service = new OrderService(mockRepository.Object);

        var result = await service.CancelOrderAsync(
            1, 100, CancellationToken.None);

        Assert.True(result);
        Assert.Equal("Cancelled", order.OrderStatus);
        Assert.Equal("Pending", order.Payments.First().PaymentStatus);

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            1, 2, It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.CommitTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 19: Order not found
    [Fact]
    public async Task CancelOrderAsync_ShouldThrowException_WhenOrderIsNotFound()
    {
        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        mockRepository.Setup(r => r.GetOrderForCancellationAsync(
            1, 999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        mockRepository.Setup(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.CancelOrderAsync(1, 999, CancellationToken.None));

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 20: Another customer's order cannot be cancelled
    [Fact]
    public async Task CancelOrderAsync_ShouldThrowException_WhenOrderBelongsToAnotherCustomer()
    {
        var mockRepository = new Mock<IOrderRepository>();

        mockRepository.Setup(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        mockRepository.Setup(r => r.GetOrderForCancellationAsync(
            1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        mockRepository.Setup(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.CancelOrderAsync(1, 100, CancellationToken.None));

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 21: Already cancelled order
    [Fact]
    public async Task CancelOrderAsync_ShouldThrowException_WhenOrderIsAlreadyCancelled()
    {
        var order = CreateOrder();
        order.OrderStatus = "Cancelled";

        var mockRepository = CreateCancellationRepository(order);
        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelOrderAsync(1, 100, CancellationToken.None));

        Assert.Equal("This order cannot be cancelled.", exception.Message);

        mockRepository.Verify(r => r.TryCancelOrderAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 22: Shipped order cannot be cancelled
    [Fact]
    public async Task CancelOrderAsync_ShouldThrowException_WhenOrderIsShipped()
    {
        var order = CreateOrder();
        order.OrderStatus = "Shipped";

        var mockRepository = CreateCancellationRepository(order);
        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelOrderAsync(1, 100, CancellationToken.None));

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 23: Delivered order cannot be cancelled
    [Fact]
    public async Task CancelOrderAsync_ShouldThrowException_WhenOrderIsDelivered()
    {
        var order = CreateOrder();
        order.OrderStatus = "Delivered";

        var mockRepository = CreateCancellationRepository(order);
        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelOrderAsync(1, 100, CancellationToken.None));

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 24: Invalid customer ID
    [Fact]
    public async Task CancelOrderAsync_ShouldThrowException_WhenUserIdIsInvalid()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CancelOrderAsync(0, 100, CancellationToken.None));

        mockRepository.Verify(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 25: Invalid order ID
    [Fact]
    public async Task CancelOrderAsync_ShouldThrowException_WhenOrderIdIsInvalid()
    {
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelOrderAsync(1, 0, CancellationToken.None));

        mockRepository.Verify(r => r.BeginTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 26: Stock restoration failure causes rollback
    [Fact]
    public async Task CancelOrderAsync_ShouldRollback_WhenStockRestorationFails()
    {
        var order = CreateOrder();

        var mockRepository = CreateCancellationRepository(
            order,
            cancellationSuccessful: true,
            inventoryRestorationSuccessful: false);

        var service = new OrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelOrderAsync(1, 100, CancellationToken.None));

        Assert.Equal(
            "Unable to restore stock for product 1.",
            exception.Message);

        mockRepository.Verify(r => r.TryCancelOrderAsync(
            1, 100, It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.RestoreInventoryAsync(
            1, 2, It.IsAny<CancellationToken>()), Times.Once);

        mockRepository.Verify(r => r.SaveChangesAsync(
            It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.CommitTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Never);

        mockRepository.Verify(r => r.RollbackTransactionAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
