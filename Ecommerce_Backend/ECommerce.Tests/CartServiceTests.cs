
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests;

public class CartServiceTests
{
    private static Cart CreateCart()
    {
        return new Cart
        {
            CartId = 10,
            UserId = 1,
            CreatedAt = DateTime.UtcNow,
            CartItems = new List<CartItem>()
        };
    }

    private static Product CreateProduct()
    {
        return new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Description = "Test Laptop",
            Price = 50000,
            CategoryId = 1,
            IsActive = true
        };
    }

    [Fact]
    public async Task GetCartAsync_ShouldReturnCart_WhenCartExists()
    {
        // Arrange
        var cart = CreateCart();
        var mockRepository = new Mock<ICartRepository>();

        mockRepository
            .Setup(r => r.GetCartByUserIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        var service = new CartService(mockRepository.Object);

        // Act
        var result = await service.GetCartAsync(
            1, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.CartId);
        Assert.Equal(1, result.UserId);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(0, result.TotalAmount);
    }

    [Fact]
    public async Task AddItemAsync_ShouldAddNewProduct_WhenStockIsAvailable()
    {
        // Arrange
        var cart = CreateCart();
        var product = CreateProduct();
        var mockRepository = new Mock<ICartRepository>();

        mockRepository
            .Setup(r => r.GetProductAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        mockRepository
            .Setup(r => r.GetAvailableStockAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        mockRepository
            .Setup(r => r.GetCartByUserIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.GetCartItemAsync(
                10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CartItem?)null);

        // FIX: Assign the Product navigation property
        // before adding the item to the cart.
        mockRepository
            .Setup(r => r.AddCartItemAsync(
                It.IsAny<CartItem>(),
                It.IsAny<CancellationToken>()))
            .Callback<CartItem, CancellationToken>((item, _) =>
            {
                item.Product = product;
                cart.CartItems.Add(item);
            })
            .Returns((CartItem item, CancellationToken _) =>
                Task.FromResult(item));

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        var service = new CartService(mockRepository.Object);

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 2
        };

        // Act
        var result = await service.AddItemAsync(
            1, dto, CancellationToken.None);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(50000, result.Items[0].UnitPrice);
        Assert.Equal(100000, result.Items[0].Subtotal);
        Assert.Equal(2, result.TotalItems);
        Assert.Equal(100000, result.TotalAmount);

        mockRepository.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_ShouldIncreaseQuantity_WhenProductAlreadyExists()
    {
        // Arrange
        var cart = CreateCart();
        var product = CreateProduct();

        var existingItem = new CartItem
        {
            CartItemId = 5,
            CartId = 10,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        cart.CartItems.Add(existingItem);

        var mockRepository = new Mock<ICartRepository>();

        mockRepository
            .Setup(r => r.GetProductAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        mockRepository
            .Setup(r => r.GetAvailableStockAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        mockRepository
            .Setup(r => r.GetCartByUserIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.GetCartItemAsync(
                10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingItem);

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        var service = new CartService(mockRepository.Object);

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 3
        };

        // Act
        var result = await service.AddItemAsync(
            1, dto, CancellationToken.None);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal(5, result.Items[0].Quantity);
        Assert.Equal(5, result.TotalItems);

        mockRepository.Verify(
            r => r.UpdateCartItemAsync(
                existingItem, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenProductIsInactive()
    {
        // Arrange
        var product = CreateProduct();
        product.IsActive = false;

        var mockRepository = new Mock<ICartRepository>();

        mockRepository
            .Setup(r => r.GetProductAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var service = new CartService(mockRepository.Object);

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 1
        };

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddItemAsync(
                1, dto, CancellationToken.None));

        // Assert
        Assert.Equal(
            "Product does not exist or is unavailable.",
            exception.Message);
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenStockIsInsufficient()
    {
        // Arrange
        var cart = CreateCart();
        var product = CreateProduct();

        var existingItem = new CartItem
        {
            CartItemId = 5,
            CartId = 10,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        var mockRepository = new Mock<ICartRepository>();

        mockRepository
            .Setup(r => r.GetProductAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        mockRepository
            .Setup(r => r.GetAvailableStockAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        mockRepository
            .Setup(r => r.GetCartByUserIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.GetCartItemAsync(
                10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingItem);

        var service = new CartService(mockRepository.Object);

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 5
        };

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddItemAsync(
                1, dto, CancellationToken.None));

        // Assert
        Assert.Contains("Insufficient stock", exception.Message);

        mockRepository.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldUpdateQuantity_WhenItemExists()
    {
        // Arrange
        var cart = CreateCart();
        var product = CreateProduct();

        var existingItem = new CartItem
        {
            CartItemId = 5,
            CartId = 10,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        cart.CartItems.Add(existingItem);

        var mockRepository = new Mock<ICartRepository>();

        mockRepository
            .Setup(r => r.GetCartByUserIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.GetCartItemAsync(
                10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingItem);

        mockRepository
            .Setup(r => r.GetProductAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        mockRepository
            .Setup(r => r.GetAvailableStockAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        var service = new CartService(mockRepository.Object);

        var dto = new UpdateCartItemDto
        {
            Quantity = 5
        };

        // Act
        var result = await service.UpdateItemAsync(
            1, 1, dto, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Items[0].Quantity);
        Assert.Equal(5, result.TotalItems);

        mockRepository.Verify(
            r => r.UpdateCartItemAsync(
                existingItem, It.IsAny<CancellationToken>()),
            Times.Once);

        mockRepository.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldThrowException_WhenQuantityIsZero()
    {
        // Arrange
        var mockRepository = new Mock<ICartRepository>();
        var service = new CartService(mockRepository.Object);

        var dto = new UpdateCartItemDto
        {
            Quantity = 0
        };

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateItemAsync(
                1, 1, dto, CancellationToken.None));

        // Assert
        Assert.Equal(
            "Quantity must be at least 1.",
            exception.Message);
    }

    [Fact]
    public async Task RemoveItemAsync_ShouldRemoveItem_WhenItemExists()
    {
        // Arrange
        var cart = CreateCart();
        var product = CreateProduct();

        var existingItem = new CartItem
        {
            CartItemId = 5,
            CartId = 10,
            ProductId = 1,
            Quantity = 2,
            Product = product
        };

        var mockRepository = new Mock<ICartRepository>();

        mockRepository
            .Setup(r => r.GetCartByUserIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.GetCartItemAsync(
                10, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingItem);

        var service = new CartService(mockRepository.Object);

        // Act
        var result = await service.RemoveItemAsync(
            1, 1, CancellationToken.None);

        // Assert
        Assert.True(result);

        mockRepository.Verify(
            r => r.RemoveCartItemAsync(
                existingItem, It.IsAny<CancellationToken>()),
            Times.Once);

        mockRepository.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
