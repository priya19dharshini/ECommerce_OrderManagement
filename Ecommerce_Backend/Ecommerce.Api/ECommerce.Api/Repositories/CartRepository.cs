
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get a customer's cart.
    public async Task<Cart?> GetCartByUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Carts
            .FirstOrDefaultAsync(
                c => c.UserId == userId,
                cancellationToken);
    }

    // Create a new cart for a customer.
    public async Task<Cart> CreateCartAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var cart = new Cart
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Carts.AddAsync(
            cart,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return cart;
    }

    // Find an existing product in the cart.
    public async Task<CartItem?> GetCartItemAsync(
        int cartId,
        int productId,
        CancellationToken cancellationToken)
    {
        return await _context.CartItems
            .FirstOrDefaultAsync(
                ci => ci.CartId == cartId &&
                      ci.ProductId == productId,
                cancellationToken);
    }

    // Get product details.
    public async Task<Product?> GetProductAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .FirstOrDefaultAsync(
                p => p.ProductId == productId,
                cancellationToken);
    }

    // Get available stock from Inventory.
    public async Task<int> GetAvailableStockAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        return await _context.Inventory
            .Where(i => i.ProductId == productId)
            .Select(i => i.AvailableStock)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // Add a cart item.
    public async Task<CartItem> AddCartItemAsync(
        CartItem cartItem,
        CancellationToken cancellationToken)
    {
        await _context.CartItems.AddAsync(
            cartItem,
            cancellationToken);

        return cartItem;
    }

    // Update an existing cart item.
    public Task UpdateCartItemAsync(
        CartItem cartItem,
        CancellationToken cancellationToken)
    {
        _context.CartItems.Update(cartItem);

        return Task.CompletedTask;
    }

    // Remove an item from the cart.
    public Task RemoveCartItemAsync(
        CartItem cartItem,
        CancellationToken cancellationToken)
    {
        _context.CartItems.Remove(cartItem);

        return Task.CompletedTask;
    }

    // Get cart with its products.
    public async Task<Cart?> GetCartWithItemsAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Carts
            .AsNoTracking()
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(
                c => c.UserId == userId,
                cancellationToken);
    }

    // Save pending database changes.
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
