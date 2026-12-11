
using ECommerce.Api.DTOs.Cart;

namespace ECommerce.Api.Services.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<CartResponseDto> AddItemAsync(
        int userId,
        AddCartItemDto dto,
        CancellationToken cancellationToken);

    Task<CartResponseDto?> UpdateItemAsync(
        int userId,
        int productId,
        UpdateCartItemDto dto,
        CancellationToken cancellationToken);

    Task<bool> RemoveItemAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken);
}
