
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Dashboard;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(
        CancellationToken cancellationToken)
    {
        var totalSales = await _context.Payments
            .AsNoTracking()
            .Where(p => p.PaymentStatus == "Success")
            .SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;

        var totalOrders = await _context.Orders
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var totalProducts = await _context.Products
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var totalCustomers = await _context.Users
            .AsNoTracking()
            .CountAsync(u => u.Role == "Customer", cancellationToken);

        return new DashboardSummaryDto
        {
            TotalSales = totalSales,
            TotalOrders = totalOrders,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers
        };
    }

    public async Task<SalesStatisticsDto> GetSalesStatisticsAsync(
        CancellationToken cancellationToken)
    {
        var orderStatusSummary = await _context.Orders
            .AsNoTracking()
            .GroupBy(o => o.OrderStatus)
            .Select(group => new OrderStatusSummaryDto
            {
                OrderStatus = group.Key,
                OrderCount = group.Count()
            })
            .ToListAsync(cancellationToken);

        var productSales = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order != null &&
                         oi.Order.OrderStatus != "Cancelled")
            .GroupBy(oi => new
            {
                oi.ProductId,
                ProductName = oi.Product != null
                    ? oi.Product.ProductName
                    : string.Empty
            })
            .Select(group => new ProductSalesDto
            {
                ProductId = group.Key.ProductId,
                ProductName = group.Key.ProductName,
                TotalQuantitySold = group.Sum(oi => oi.Quantity),
                TotalRevenue = group.Sum(
                    oi => oi.UnitPrice * oi.Quantity)
            })
            .OrderByDescending(p => p.TotalRevenue)
            .ToListAsync(cancellationToken);

        return new SalesStatisticsDto
        {
            OrderStatusSummary = orderStatusSummary,
            ProductSales = productSales
        };
    }
}
