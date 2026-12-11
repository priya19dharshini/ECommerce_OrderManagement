
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _repository;

    public CartService(ICartRepository repository)
    {
        _repository = repository;
    }

    // Get the customer's cart.
    public async Task<CartResponseDto> GetCartAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var cart = await _repository.GetCartByUserIdAsync(
            userId, cancellationToken);

        // Create a cart if the customer does not have one.
        if (cart == null)
        {
            await _repository.CreateCartAsync(
                userId, cancellationToken);
        }

        return await BuildCartResponseAsync(
            userId, cancellationToken);
    }

    // Add a product to the cart.
    public async Task<CartResponseDto> AddItemAsync(
        int userId,
        AddCartItemDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.Quantity < 1)
        {
            throw new InvalidOperationException(
                "Quantity must be at least 1.");
        }

        var product = await _repository.GetProductAsync(
            dto.ProductId, cancellationToken);

        if (product == null || !product.IsActive)
        {
            throw new InvalidOperationException(
                "Product does not exist or is unavailable.");
        }

        int availableStock =
            await _repository.GetAvailableStockAsync(
                dto.ProductId, cancellationToken);

        var cart = await _repository.GetCartByUserIdAsync(
            userId, cancellationToken);

        if (cart == null)
        {
            cart = await _repository.CreateCartAsync(
                userId, cancellationToken);
        }

        var existingItem = await _repository.GetCartItemAsync(
            cart.CartId,
            dto.ProductId,
            cancellationToken);

        long requestedQuantity =
            (long)(existingItem?.Quantity ?? 0) + dto.Quantity;

        if (requestedQuantity > availableStock)
        {
            throw new InvalidOperationException(
                $"Insufficient stock. Available quantity: {availableStock}.");
        }

        if (existingItem != null)
        {
            existingItem.Quantity = (int)requestedQuantity;

            await _repository.UpdateCartItemAsync(
                existingItem, cancellationToken);
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.CartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };

            await _repository.AddCartItemAsync(
                cartItem, cancellationToken);
        }

        await _repository.SaveChangesAsync(cancellationToken);

        return await BuildCartResponseAsync(
            userId, cancellationToken);
    }

    // Update the quantity of an existing cart item.
    public async Task<CartResponseDto?> UpdateItemAsync(
        int userId,
        int productId,
        UpdateCartItemDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.Quantity < 1)
        {
            throw new InvalidOperationException(
                "Quantity must be at least 1.");
        }

        var cart = await _repository.GetCartByUserIdAsync(
            userId, cancellationToken);

        if (cart == null)
            return null;

        var cartItem = await _repository.GetCartItemAsync(
            cart.CartId,
            productId,
            cancellationToken);

        if (cartItem == null)
            return null;

        var product = await _repository.GetProductAsync(
            productId, cancellationToken);

        if (product == null || !product.IsActive)
        {
            throw new InvalidOperationException(
                "Product does not exist or is unavailable.");
        }

        int availableStock =
            await _repository.GetAvailableStockAsync(
                productId, cancellationToken);

        if (dto.Quantity > availableStock)
        {
            throw new InvalidOperationException(
                $"Insufficient stock. Available quantity: {availableStock}.");
        }

        cartItem.Quantity = dto.Quantity;

        await _repository.UpdateCartItemAsync(
            cartItem, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        return await BuildCartResponseAsync(
            userId, cancellationToken);
    }

    // Remove a product from the cart.
    public async Task<bool> RemoveItemAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken)
    {
        var cart = await _repository.GetCartByUserIdAsync(
            userId, cancellationToken);

        if (cart == null)
            return false;

        var cartItem = await _repository.GetCartItemAsync(
            cart.CartId,
            productId,
            cancellationToken);

        if (cartItem == null)
            return false;

        await _repository.RemoveCartItemAsync(
            cartItem, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }

    // Build the cart response and calculate totals.
    private async Task<CartResponseDto> BuildCartResponseAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var cart = await _repository.GetCartWithItemsAsync(
            userId, cancellationToken);

        if (cart == null)
        {
            throw new InvalidOperationException(
                "Unable to retrieve the customer's cart.");
        }

        var response = new CartResponseDto
        {
            CartId = cart.CartId,
            UserId = cart.UserId
        };

        foreach (var item in cart.CartItems)
        {
            if (item.Product == null)
                continue;

            int availableStock =
                await _repository.GetAvailableStockAsync(
                    item.ProductId, cancellationToken);

            decimal subtotal =
                item.Product.Price * item.Quantity;

            response.Items.Add(new CartItemResponseDto
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                Subtotal = subtotal,
                AvailableStock = availableStock
            });
        }

        response.TotalItems = response.Items.Sum(
            item => item.Quantity);

        response.TotalAmount = response.Items.Sum(
            item => item.Subtotal);

        return response;
    }
}
