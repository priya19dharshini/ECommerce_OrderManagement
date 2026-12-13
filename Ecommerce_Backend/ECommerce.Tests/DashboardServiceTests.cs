
using ECommerce.Api.DTOs.Dashboard;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests.Services;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetDashboardSummaryAsync_ShouldReturnSummary()
    {
        // Arrange
        var expected = new DashboardSummaryDto
        {
            TotalSales = 50000m,
            TotalOrders = 10,
            TotalProducts = 20,
            TotalCustomers = 8
        };

        var mockRepository = new Mock<IDashboardRepository>();

        mockRepository
            .Setup(r => r.GetDashboardSummaryAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var service = new DashboardService(mockRepository.Object);

        // Act
        var result = await service.GetDashboardSummaryAsync(
            CancellationToken.None);

        // Assert
        Assert.Equal(50000m, result.TotalSales);
        Assert.Equal(10, result.TotalOrders);
        Assert.Equal(20, result.TotalProducts);
        Assert.Equal(8, result.TotalCustomers);

        mockRepository.Verify(r => r.GetDashboardSummaryAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_ShouldReturnStatistics()
    {
        // Arrange
        var expected = new SalesStatisticsDto
        {
            OrderStatusSummary = new List<OrderStatusSummaryDto>
            {
                new()
                {
                    OrderStatus = "Paid",
                    OrderCount = 5
                },
                new()
                {
                    OrderStatus = "Cancelled",
                    OrderCount = 2
                }
            },

            ProductSales = new List<ProductSalesDto>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Laptop",
                    TotalQuantitySold = 5,
                    TotalRevenue = 250000m
                }
            }
        };

        var mockRepository = new Mock<IDashboardRepository>();

        mockRepository
            .Setup(r => r.GetSalesStatisticsAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var service = new DashboardService(mockRepository.Object);

        // Act
        var result = await service.GetSalesStatisticsAsync(
            CancellationToken.None);

        // Assert
        Assert.Equal(2, result.OrderStatusSummary.Count);

        Assert.Equal("Paid", result.OrderStatusSummary[0].OrderStatus);
        Assert.Equal(5, result.OrderStatusSummary[0].OrderCount);

        Assert.Single(result.ProductSales);
        Assert.Equal("Laptop", result.ProductSales[0].ProductName);
        Assert.Equal(5, result.ProductSales[0].TotalQuantitySold);
        Assert.Equal(250000m, result.ProductSales[0].TotalRevenue);

        mockRepository.Verify(r => r.GetSalesStatisticsAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_ShouldReturnEmptyStatistics()
    {
        // Arrange
        var expected = new SalesStatisticsDto();

        var mockRepository = new Mock<IDashboardRepository>();

        mockRepository
            .Setup(r => r.GetSalesStatisticsAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var service = new DashboardService(mockRepository.Object);

        // Act
        var result = await service.GetSalesStatisticsAsync(
            CancellationToken.None);

        // Assert
        Assert.Empty(result.OrderStatusSummary);
        Assert.Empty(result.ProductSales);
    }
}
