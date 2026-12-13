using ECommerce.Api.DTOs.Dashboard;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(
        CancellationToken cancellationToken);

    Task<SalesStatisticsDto> GetSalesStatisticsAsync(
        CancellationToken cancellationToken);
}