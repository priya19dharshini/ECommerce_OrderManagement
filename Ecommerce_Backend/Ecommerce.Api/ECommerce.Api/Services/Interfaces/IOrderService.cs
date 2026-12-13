
using ECommerce.Api.DTOs.Order;

namespace ECommerce.Api.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request,
        CancellationToken cancellationToken);
}
