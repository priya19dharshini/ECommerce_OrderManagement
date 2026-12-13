
using ECommerce.Api.DTOs.AdminOrder;

namespace ECommerce.Api.Services.Interfaces;

public interface IAdminOrderService
{
    Task<List<AdminOrderResponseDto>> GetAllOrdersAsync(
        string? status,
        CancellationToken cancellationToken);

    Task<AdminOrderDetailsDto?> GetOrderDetailsAsync(
        int orderId,
        CancellationToken cancellationToken);

    Task<bool> UpdateOrderStatusAsync(
        int orderId,
        UpdateOrderStatusDto request,
        CancellationToken cancellationToken);
}
