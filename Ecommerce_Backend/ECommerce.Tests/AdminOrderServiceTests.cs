
using ECommerce.Api.DTOs.AdminOrder;
using ECommerce.Api.Entities;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class AdminOrderServiceTests
{
    private static Order CreateOrder(
        int orderId = 100,
        string status = "Paid")
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 50000,
            CategoryId = 1,
            IsActive = true
        };

        return new Order
        {
            OrderId = orderId,
            UserId = 1,
            User = new User
            {
                UserId = 1,
                Name = "Test Customer",
                Email = "customer@test.com",
                Role = "Customer"
            },
            OrderDate = DateTime.UtcNow,
            TotalAmount = 100000,
            OrderStatus = status,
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
                    PaymentStatus = "Success"
                }
            }
        };
    }

    // TEST 1: Retrieve all orders
    [Fact]
    public async Task GetAllOrdersAsync_ShouldReturnAllOrders()
    {
        var orders = new List<Order>
        {
            CreateOrder(101),
            CreateOrder(102)
        };

        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetAllOrdersAsync(
            null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);

        var service = new AdminOrderService(mockRepository.Object);

        var result = await service.GetAllOrdersAsync(
            null, CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Equal(101, result[0].OrderId);
        Assert.Equal(102, result[1].OrderId);
        Assert.Equal("Test Customer", result[0].CustomerName);
        Assert.Equal("customer@test.com", result[0].CustomerEmail);
        Assert.Equal("Paid", result[0].OrderStatus);
        Assert.Equal("COD", result[0].PaymentMethod);
        Assert.Equal("Success", result[0].PaymentStatus);

        mockRepository.Verify(r => r.GetAllOrdersAsync(
            null, It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 2: Filter orders by status
    [Fact]
    public async Task GetAllOrdersAsync_ShouldPassStatusFilterToRepository()
    {
        var orders = new List<Order>
        {
            CreateOrder(101, "Shipped")
        };

        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetAllOrdersAsync(
            "Shipped", It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);

        var service = new AdminOrderService(mockRepository.Object);

        var result = await service.GetAllOrdersAsync(
            "Shipped", CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("Shipped", result[0].OrderStatus);

        mockRepository.Verify(r => r.GetAllOrdersAsync(
            "Shipped", It.IsAny<CancellationToken>()), Times.Once);
    }

    // TEST 3: Retrieve order details
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldReturnCustomerAndProductDetails()
    {
        var order = CreateOrder();

        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var service = new AdminOrderService(mockRepository.Object);

        var result = await service.GetOrderDetailsAsync(
            100, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(100, result.OrderId);
        Assert.Equal(1, result.UserId);
        Assert.Equal("Test Customer", result.CustomerName);
        Assert.Equal("customer@test.com", result.CustomerEmail);
        Assert.Equal("Chennai, Tamil Nadu", result.DeliveryAddress);
        Assert.Equal("COD", result.PaymentMethod);
        Assert.Equal("Success", result.PaymentStatus);

        Assert.Single(result.Items);
        Assert.Equal(1, result.Items[0].ProductId);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(50000m, result.Items[0].UnitPrice);
        Assert.Equal(100000m, result.Items[0].Subtotal);
    }

    // TEST 4: Order not found
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldReturnNull_WhenOrderDoesNotExist()
    {
        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var service = new AdminOrderService(mockRepository.Object);

        var result = await service.GetOrderDetailsAsync(
            999, CancellationToken.None);

        Assert.Null(result);
    }

    // TEST 5: Successfully update Paid to Processing
    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldUpdatePaidOrderToProcessing()
    {
        var order = CreateOrder(100, "Paid");

        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        mockRepository.Setup(r => r.UpdateOrderStatusAsync(
            order, "Processing", It.IsAny<CancellationToken>()))
            .Callback<Order, string, CancellationToken>(
                (updatedOrder, status, _) =>
                    updatedOrder.OrderStatus = status)
            .ReturnsAsync(true);

        var service = new AdminOrderService(mockRepository.Object);

        var result = await service.UpdateOrderStatusAsync(
            100,
            new UpdateOrderStatusDto { OrderStatus = "Processing" },
            CancellationToken.None);

        Assert.True(result);
        Assert.Equal("Processing", order.OrderStatus);

        // Payment status must remain unchanged.
        Assert.Equal("Success", order.Payments.First().PaymentStatus);

        mockRepository.Verify(r => r.UpdateOrderStatusAsync(
            order, "Processing", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // TEST 6: Successfully update Processing to Shipped
    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldUpdateProcessingOrderToShipped()
    {
        var order = CreateOrder(100, "Processing");

        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        mockRepository.Setup(r => r.UpdateOrderStatusAsync(
            order, "Shipped", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new AdminOrderService(mockRepository.Object);

        var result = await service.UpdateOrderStatusAsync(
            100,
            new UpdateOrderStatusDto { OrderStatus = "Shipped" },
            CancellationToken.None);

        Assert.True(result);

        mockRepository.Verify(r => r.UpdateOrderStatusAsync(
            order, "Shipped", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // TEST 7: Invalid order status
    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldThrowException_WhenStatusIsInvalid()
    {
        var mockRepository = new Mock<IAdminOrderRepository>();

        var service = new AdminOrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.UpdateOrderStatusAsync(
                100,
                new UpdateOrderStatusDto { OrderStatus = "Unknown" },
                CancellationToken.None));

        Assert.Equal("Invalid order status.", exception.Message);

        mockRepository.Verify(r => r.GetOrderDetailsAsync(
            It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // TEST 8: Invalid status transition
    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldRejectPaidToDeliveredTransition()
    {
        var order = CreateOrder(100, "Paid");

        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var service = new AdminOrderService(mockRepository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateOrderStatusAsync(
                100,
                new UpdateOrderStatusDto { OrderStatus = "Delivered" },
                CancellationToken.None));

        mockRepository.Verify(r => r.UpdateOrderStatusAsync(
            It.IsAny<Order>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 9: Cancellation must use the existing cancellation workflow
    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldRejectCancellationThroughStatusEndpoint()
    {
        var order = CreateOrder(100, "Paid");

        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var service = new AdminOrderService(mockRepository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateOrderStatusAsync(
                100,
                new UpdateOrderStatusDto { OrderStatus = "Cancelled" },
                CancellationToken.None));

        Assert.Equal(
            "Use the order cancellation workflow to cancel an order.",
            exception.Message);

        mockRepository.Verify(r => r.UpdateOrderStatusAsync(
            It.IsAny<Order>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    // TEST 10: Order not found during status update
    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldReturnFalse_WhenOrderDoesNotExist()
    {
        var mockRepository = new Mock<IAdminOrderRepository>();

        mockRepository.Setup(r => r.GetOrderDetailsAsync(
            999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var service = new AdminOrderService(mockRepository.Object);

        var result = await service.UpdateOrderStatusAsync(
            999,
            new UpdateOrderStatusDto { OrderStatus = "Processing" },
            CancellationToken.None);

        Assert.False(result);

        mockRepository.Verify(r => r.UpdateOrderStatusAsync(
            It.IsAny<Order>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }
}
