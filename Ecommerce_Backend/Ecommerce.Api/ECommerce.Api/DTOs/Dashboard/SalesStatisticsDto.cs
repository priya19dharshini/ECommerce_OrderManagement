
namespace ECommerce.Api.DTOs.Dashboard;

public class SalesStatisticsDto
{
    public List<OrderStatusSummaryDto> OrderStatusSummary { get; set; } = new();

    public List<ProductSalesDto> ProductSales { get; set; } = new();
}
