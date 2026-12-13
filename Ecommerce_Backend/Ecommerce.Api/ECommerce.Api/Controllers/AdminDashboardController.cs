using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/admin/dashboard")]
[Authorize(Roles = "Admin")]
public class AdminDashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public AdminDashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetDashboardSummary(
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetDashboardSummaryAsync(
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("sales-statistics")]
    public async Task<IActionResult> GetSalesStatistics(
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetSalesStatisticsAsync(
            cancellationToken);

        return Ok(result);
    }
}