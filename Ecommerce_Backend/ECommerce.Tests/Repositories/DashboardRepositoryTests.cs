
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests.Repositories;

public class DashboardRepositoryTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ShouldReturnCorrectTotals()
    {
        // Arrange
        using var context = CreateContext();

        context.Users.AddRange(
            new User
            {
                UserId = 1,
                Name = "Admin",
                Email = "admin@test.com",
                PasswordHash = "hash",
                Role = "Admin"
            },
            new User
            {
                UserId = 2,
                Name = "Customer 1",
                Email = "customer1@test.com",
                PasswordHash = "hash",
                Role = "Customer"
            },
            new User
            {
                UserId = 3,
                Name = "Customer 2",
                Email = "customer2@test.com",
                PasswordHash = "hash",
                Role = "Customer"
            }
        );

        context.Products.AddRange(
            new Product { ProductId = 1, ProductName = "Laptop", Price = 50000, CategoryId = 1 },
            new Product { ProductId = 2, ProductName = "Phone", Price = 20000, CategoryId = 1 }
        );

        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 2,
                TotalAmount = 50000,
                OrderStatus = "Paid",
                DeliveryAddress = "Chennai"
            },
            new Order
            {
                OrderId = 2,
                UserId = 3,
                TotalAmount = 20000,
                OrderStatus = "Cancelled",
                DeliveryAddress = "Madurai"
            }
        );

        context.Payments.AddRange(
            new Payment
            {
                PaymentId = 1,
                OrderId = 1,
                PaymentMethod = "COD",
                Amount = 50000,
                PaymentStatus = "Success"
            },
            new Payment
            {
                PaymentId = 2,
                OrderId = 2,
                PaymentMethod = "COD",
                Amount = 20000,
                PaymentStatus = "Refunded"
            }
        );

        await context.SaveChangesAsync();

        var repository = new DashboardRepository(context);

        // Act
        var result = await repository.GetDashboardSummaryAsync(
            CancellationToken.None);

        // Assert
        Assert.Equal(50000m, result.TotalSales);
        Assert.Equal(2, result.TotalOrders);
        Assert.Equal(2, result.TotalProducts);
        Assert.Equal(2, result.TotalCustomers);
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ShouldReturnZero_WhenDatabaseIsEmpty()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new DashboardRepository(context);

        // Act
        var result = await repository.GetDashboardSummaryAsync(
            CancellationToken.None);

        // Assert
        Assert.Equal(0m, result.TotalSales);
        Assert.Equal(0, result.TotalOrders);
        Assert.Equal(0, result.TotalProducts);
        Assert.Equal(0, result.TotalCustomers);
    }

    public void Dispose()
    {
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_ShouldReturnOrderStatusSummary()
    {
        using var context = CreateContext();

        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 1,
                TotalAmount = 1000,
                OrderStatus = "Paid",
                DeliveryAddress = "Chennai"
            },
            new Order
            {
                OrderId = 2,
                UserId = 1,
                TotalAmount = 500,
                OrderStatus = "Paid",
                DeliveryAddress = "Madurai"
            },
            new Order
            {
                OrderId = 3,
                UserId = 1,
                TotalAmount = 200,
                OrderStatus = "Cancelled",
                DeliveryAddress = "Trichy"
            }
        );

        await context.SaveChangesAsync();

        var repository = new DashboardRepository(context);

        var result = await repository.GetSalesStatisticsAsync(
            CancellationToken.None);

        Assert.Equal(2, result.OrderStatusSummary.Count);

        Assert.Contains(result.OrderStatusSummary,
            x => x.OrderStatus == "Paid" && x.OrderCount == 2);

        Assert.Contains(result.OrderStatusSummary,
            x => x.OrderStatus == "Cancelled" && x.OrderCount == 1);
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_ShouldExcludeCancelledOrdersFromProductSales()
    {
        using var context = CreateContext();

        context.Products.Add(
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 50000,
                CategoryId = 1
            });

        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 1,
                TotalAmount = 100000,
                OrderStatus = "Paid",
                DeliveryAddress = "Chennai"
            },
            new Order
            {
                OrderId = 2,
                UserId = 1,
                TotalAmount = 50000,
                OrderStatus = "Cancelled",
                DeliveryAddress = "Madurai"
            }
        );

        context.OrderItems.AddRange(
            new OrderItem
            {
                OrderItemId = 1,
                OrderId = 1,
                ProductId = 1,
                Quantity = 2,
                UnitPrice = 50000
            },
            new OrderItem
            {
                OrderItemId = 2,
                OrderId = 2,
                ProductId = 1,
                Quantity = 1,
                UnitPrice = 50000
            }
        );

        await context.SaveChangesAsync();

        var repository = new DashboardRepository(context);

        var result = await repository.GetSalesStatisticsAsync(
            CancellationToken.None);

        var product = Assert.Single(result.ProductSales);

        Assert.Equal(1, product.ProductId);
        Assert.Equal("Laptop", product.ProductName);
        Assert.Equal(2, product.TotalQuantitySold);
        Assert.Equal(100000m, product.TotalRevenue);
    }

}
