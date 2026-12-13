
using ECommerce.Api.DTOs.Order;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class OrderServiceTests
{
    // Common test data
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

    private static Cart CreateCart(Product product, int quantity = 2)
    {
        var cart = new Cart
        {
            CartId = 10,
            UserId = 1,
            CartItems = new List<CartItem>()
        };

        cart.CartItems.Add(new CartItem
        {
            CartItemId = 1,
            CartId = 10,
            ProductId = product.ProductId,
            Quantity = quantity,
            Product = product
        });

        return cart;
    }

    private static CheckoutRequestDto CreateCheckoutRequest()
    {
        return new CheckoutRequestDto
        {
            DeliveryAddress = "Chennai, Tamil Nadu",
            PaymentMethod = "COD"
        };
    }

    private static Mock<IOrderRepository> CreateSuccessfulRepository(
        Cart cart,
        Inventory inventory)
    {
        var mock = new Mock<IOrderRepository>();

        mock.Setup(r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mock.Setup(r => r.GetInventoryByProductIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inventory);

        mock.Setup(r => r.TryReduceInventoryAsync(
                1,
                2,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        mock.Setup(r => r.AddOrderAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) =>
                order.OrderId = 100)
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.AddPaymentAsync(
                It.IsAny<Payment>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.ClearCartAsync(
                cart, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.CommitTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        return mock;
    }

    // TEST 1: Successful checkout
    [Fact]
    public async Task CheckoutAsync_ShouldCreateOrder_WhenCartAndStockAreAvailable()
    {
        // Arrange
        var product = CreateProduct();
        var cart = CreateCart(product);

        var inventory = new Inventory
        {
            InventoryId = 1,
            ProductId = 1,
            AvailableStock = 10,
            ReorderLevel = 2
        };

        var mockRepository = CreateSuccessfulRepository(cart, inventory);
        var service = new OrderService(mockRepository.Object);

        Payment? createdPayment = null;

        mockRepository
            .Setup(r => r.AddPaymentAsync(
                It.IsAny<Payment>(),
                It.IsAny<CancellationToken>()))
            .Callback<Payment, CancellationToken>((payment, _) =>
                createdPayment = payment)
            .Returns(Task.CompletedTask);

        // Act
        var result = await service.CheckoutAsync(
            1,
            CreateCheckoutRequest(),
            CancellationToken.None);

        // Assert
        Assert.Equal(100, result.OrderId);
        Assert.Equal(100000m, result.TotalAmount);
        Assert.Equal("Paid", result.OrderStatus);
        Assert.Equal("Chennai, Tamil Nadu", result.DeliveryAddress);
        Assert.Equal("COD", result.PaymentMethod);
        Assert.Equal("Success", result.PaymentStatus);

        Assert.Single(result.Items);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(50000m, result.Items[0].UnitPrice);
        Assert.Equal(100000m, result.Items[0].Subtotal);

        mockRepository.Verify(
            r => r.TryReduceInventoryAsync(
                1,
                2,
                It.IsAny<CancellationToken>()),
            Times.Once);

        Assert.NotNull(createdPayment);
        Assert.Equal(100, createdPayment.OrderId);
        Assert.Equal(100000m, createdPayment.Amount);
        Assert.Equal("COD", createdPayment.PaymentMethod);
        Assert.Equal("Success", createdPayment.PaymentStatus);

        mockRepository.Verify(
            r => r.CommitTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);

        mockRepository.Verify(
            r => r.ClearCartAsync(
                cart,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // TEST 2: Empty cart
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenCartIsEmpty()
    {
        // Arrange
        var emptyCart = new Cart
        {
            CartId = 10,
            UserId = 1,
            CartItems = new List<CartItem>()
        };

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository
            .Setup(r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyCart);

        mockRepository
            .Setup(r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                CreateCheckoutRequest(),
                CancellationToken.None));

        // Assert
        Assert.Equal("Your shopping cart is empty.", exception.Message);

        mockRepository.Verify(
            r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);

        mockRepository.Verify(
            r => r.AddOrderAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // TEST 3: Insufficient stock
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenStockIsInsufficient()
    {
        // Arrange
        var product = CreateProduct();
        var cart = CreateCart(product);

        var inventory = new Inventory
        {
            InventoryId = 1,
            ProductId = 1,
            AvailableStock = 1,
            ReorderLevel = 2
        };

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository
            .Setup(r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.GetInventoryByProductIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inventory);

        mockRepository
            .Setup(r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                CreateCheckoutRequest(),
                CancellationToken.None));

        // Assert
        Assert.Equal("Insufficient stock for Laptop.", exception.Message);
        Assert.Equal(1, inventory.AvailableStock);

        mockRepository.Verify(
            r => r.AddOrderAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        mockRepository.Verify(
            r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // TEST 4: Invalid customer ID
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenUserIdIsInvalid()
    {
        // Arrange
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        // Act
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CheckoutAsync(
                0,
                CreateCheckoutRequest(),
                CancellationToken.None));

        // Assert
        Assert.Equal("Invalid customer.", exception.Message);

        mockRepository.Verify(
            r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // TEST 5: Missing delivery address
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenDeliveryAddressIsEmpty()
    {
        // Arrange
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        var request = CreateCheckoutRequest();
        request.DeliveryAddress = " ";

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                request,
                CancellationToken.None));

        // Assert
        Assert.Equal("Delivery address is required.", exception.Message);

        mockRepository.Verify(
            r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // TEST 6: Missing payment method
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenPaymentMethodIsEmpty()
    {
        // Arrange
        var mockRepository = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepository.Object);

        var request = CreateCheckoutRequest();
        request.PaymentMethod = " ";

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                request,
                CancellationToken.None));

        // Assert
        Assert.Equal("Payment method is required.", exception.Message);

        mockRepository.Verify(
            r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // TEST 7: Inactive product
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenProductIsInactive()
    {
        // Arrange
        var product = CreateProduct();
        product.IsActive = false;

        var cart = CreateCart(product);

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository
            .Setup(r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                CreateCheckoutRequest(),
                CancellationToken.None));

        // Assert
        Assert.Equal(
            "A product in your cart is unavailable.",
            exception.Message);

        mockRepository.Verify(
            r => r.AddOrderAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        mockRepository.Verify(
            r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // TEST 8: Invalid quantity
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenQuantityIsInvalid()
    {
        // Arrange
        var product = CreateProduct();
        var cart = CreateCart(product, 0);

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository
            .Setup(r => r.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);

        mockRepository
            .Setup(r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                CreateCheckoutRequest(),
                CancellationToken.None));

        // Assert
        Assert.Equal("Invalid product quantity.", exception.Message);

        mockRepository.Verify(
            r => r.AddOrderAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        mockRepository.Verify(
            r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // TEST 9: Atomic inventory reduction fails
    [Fact]
    public async Task CheckoutAsync_ShouldRollback_WhenAtomicStockReductionFails()
    {
        // Arrange
        var product = CreateProduct();
        var cart = CreateCart(product);

        var inventory = new Inventory
        {
            InventoryId = 1,
            ProductId = 1,
            AvailableStock = 10,
            ReorderLevel = 2
        };

        var mockRepository = CreateSuccessfulRepository(cart, inventory);

        mockRepository
            .Setup(r => r.TryReduceInventoryAsync(
                1,
                2,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new OrderService(mockRepository.Object);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                CreateCheckoutRequest(),
                CancellationToken.None));

        // Assert
        Assert.Equal(
            "Inventory changed during checkout. Please try again.",
            exception.Message);

        mockRepository.Verify(
            r => r.AddOrderAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        mockRepository.Verify(
            r => r.TryReduceInventoryAsync(
                1,
                2,
                It.IsAny<CancellationToken>()),
            Times.Once);

        mockRepository.Verify(
            r => r.AddPaymentAsync(
                It.IsAny<Payment>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        mockRepository.Verify(
            r => r.ClearCartAsync(
                cart,
                It.IsAny<CancellationToken>()),
            Times.Never);

        mockRepository.Verify(
            r => r.CommitTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);

        mockRepository.Verify(
            r => r.RollbackTransactionAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
