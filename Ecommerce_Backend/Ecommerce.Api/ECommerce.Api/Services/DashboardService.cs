using ECommerce.Api.DTOs.Dashboard;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(
        CancellationToken cancellationToken)
    {
        return await _dashboardRepository.GetDashboardSummaryAsync(
            cancellationToken);
    }

    public async Task<SalesStatisticsDto> GetSalesStatisticsAsync(
        CancellationToken cancellationToken)
    {
        return await _dashboardRepository.GetSalesStatisticsAsync(
            cancellationToken);
    }
}