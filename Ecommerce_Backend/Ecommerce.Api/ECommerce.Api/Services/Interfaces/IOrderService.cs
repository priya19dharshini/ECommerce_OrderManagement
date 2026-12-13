
using ECommerce.Api.DTOs.Order;

namespace ECommerce.Api.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request,
        CancellationToken cancellationToken);

    Task<List<OrderResponseDto>> GetOrderHistoryAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<OrderResponseDto?> GetOrderDetailsAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken);

    Task<bool> CancelOrderAsync(
    int userId,
    int orderId,
    CancellationToken cancellationToken);

}
