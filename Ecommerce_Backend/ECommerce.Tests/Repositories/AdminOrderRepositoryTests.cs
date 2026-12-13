
using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests.Repositories;

public class AdminOrderRepositoryTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task SeedOrdersAsync(AppDbContext context)
    {
        context.Users.Add(new User
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "customer@test.com",
            PasswordHash = "hash",
            Role = "Customer"
        });

        context.Products.Add(new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 50000,
            CategoryId = 1,
            IsActive = true
        });

        context.Orders.AddRange(
            new Order
            {
                OrderId = 101,
                UserId = 1,
                OrderDate = DateTime.UtcNow,
                TotalAmount = 100000,
                OrderStatus = "Paid",
                DeliveryAddress = "Chennai"
            },
            new Order
            {
                OrderId = 102,
                UserId = 1,
                OrderDate = DateTime.UtcNow.AddDays(-1),
                TotalAmount = 50000,
                OrderStatus = "Shipped",
                DeliveryAddress = "Madurai"
            }
        );

        context.OrderItems.AddRange(
            new OrderItem
            {
                OrderItemId = 1,
                OrderId = 101,
                ProductId = 1,
                Quantity = 2,
                UnitPrice = 50000
            },
            new OrderItem
            {
                OrderItemId = 2,
                OrderId = 102,
                ProductId = 1,
                Quantity = 1,
                UnitPrice = 50000
            }
        );

        context.Payments.AddRange(
            new Payment
            {
                PaymentId = 1,
                OrderId = 101,
                PaymentMethod = "COD",
                Amount = 100000,
                PaymentStatus = "Success"
            },
            new Payment
            {
                PaymentId = 2,
                OrderId = 102,
                PaymentMethod = "COD",
                Amount = 50000,
                PaymentStatus = "Success"
            }
        );

        await context.SaveChangesAsync();
    }

    // TEST 1: Retrieve all orders with related information
    [Fact]
    public async Task GetAllOrdersAsync_ShouldReturnOrdersWithCustomerItemsAndPayments()
    {
        using var context = CreateContext();

        await SeedOrdersAsync(context);

        var repository = new AdminOrderRepository(context);

        var result = await repository.GetAllOrdersAsync(
            null, CancellationToken.None);

        Assert.Equal(2, result.Count);

        var order = result.First(x => x.OrderId == 101);

        Assert.NotNull(order.User);
        Assert.Equal("Test Customer", order.User.Name);
        Assert.Equal("customer@test.com", order.User.Email);

        Assert.Single(order.OrderItems);
        Assert.NotNull(order.OrderItems.First().Product);
        Assert.Equal(
            "Laptop",
            order.OrderItems.First().Product.ProductName);

        Assert.Single(order.Payments);
        Assert.Equal("Success", order.Payments.First().PaymentStatus);
    }

    // TEST 2: Filter orders by status
    [Fact]
    public async Task GetAllOrdersAsync_ShouldReturnOnlyMatchingStatusOrders()
    {
        using var context = CreateContext();

        await SeedOrdersAsync(context);

        var repository = new AdminOrderRepository(context);

        var result = await repository.GetAllOrdersAsync(
            "Paid", CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(101, result[0].OrderId);
        Assert.Equal("Paid", result[0].OrderStatus);
    }

    // TEST 3: Retrieve order details by ID
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldReturnOrderWithRelatedInformation()
    {
        using var context = CreateContext();

        await SeedOrdersAsync(context);

        var repository = new AdminOrderRepository(context);

        var result = await repository.GetOrderDetailsAsync(
            101, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(101, result.OrderId);
        Assert.Equal("Test Customer", result.User?.Name);
        Assert.Equal("Chennai", result.DeliveryAddress);

        Assert.Single(result.OrderItems);
        Assert.Equal(
            "Laptop",
            result.OrderItems.First().Product?.ProductName);

        Assert.Single(result.Payments);
        Assert.Equal("COD", result.Payments.First().PaymentMethod);
    }

    // TEST 4: Return null when order does not exist
    [Fact]
    public async Task GetOrderDetailsAsync_ShouldReturnNull_WhenOrderDoesNotExist()
    {
        using var context = CreateContext();

        var repository = new AdminOrderRepository(context);

        var result = await repository.GetOrderDetailsAsync(
            999, CancellationToken.None);

        Assert.Null(result);
    }

    // TEST 5: Update order status without modifying payment status
    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldUpdateOnlyOrderStatus()
    {
        using var context = CreateContext();

        await SeedOrdersAsync(context);

        var repository = new AdminOrderRepository(context);

        var order = await repository.GetOrderDetailsAsync(
            101, CancellationToken.None);

        Assert.NotNull(order);

        var result = await repository.UpdateOrderStatusAsync(
            order, "Processing", CancellationToken.None);

        Assert.True(result);

        var updatedOrder = await context.Orders
            .AsNoTracking()
            .Include(o => o.Payments)
            .FirstAsync(o => o.OrderId == 101);

        Assert.Equal("Processing", updatedOrder.OrderStatus);

        // Payment status must remain unchanged.
        Assert.Equal(
            "Success",
            updatedOrder.Payments.First().PaymentStatus);
    }
}
