
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetCartByUserIdAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<Cart> CreateCartAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<CartItem?> GetCartItemAsync(
        int cartId,
        int productId,
        CancellationToken cancellationToken);

    Task<Product?> GetProductAsync(
        int productId,
        CancellationToken cancellationToken);

    Task<int> GetAvailableStockAsync(
        int productId,
        CancellationToken cancellationToken);

    Task<CartItem> AddCartItemAsync(
        CartItem cartItem,
        CancellationToken cancellationToken);

    Task UpdateCartItemAsync(
        CartItem cartItem,
        CancellationToken cancellationToken);

    Task RemoveCartItemAsync(
        CartItem cartItem,
        CancellationToken cancellationToken);

    Task<Cart?> GetCartWithItemsAsync(
        int userId,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}
