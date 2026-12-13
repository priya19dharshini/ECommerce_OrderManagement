
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests.Services
{
    public class InventoryServiceTests
    {
        private readonly Mock<IInventoryRepository> _repositoryMock;
        private readonly InventoryService _service;

        public InventoryServiceTests()
        {
            _repositoryMock = new Mock<IInventoryRepository>();
            _service = new InventoryService(_repositoryMock.Object);
        }

        private static Inventory CreateInventory()
        {
            return new Inventory
            {
                InventoryId = 1,
                ProductId = 10,
                AvailableStock = 50,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow,
                Product = new Product
                {
                    ProductId = 10,
                    ProductName = "Laptop",
                    Price = 50000,
                    IsActive = true
                }
            };
        }

        [Fact]
        public async Task GetAllAsync_ReturnsInventory()
        {
            var inventory = CreateInventory();

            _repositoryMock
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Inventory> { inventory });

            var result = await _service.GetAllAsync(CancellationToken.None);

            Assert.Single(result);
            Assert.Equal("Laptop", result[0].ProductName);
            Assert.Equal(50, result[0].AvailableStock);
        }

        [Fact]
        public async Task GetByProductIdAsync_ReturnsInventory()
        {
            var inventory = CreateInventory();

            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(inventory);

            var result = await _service.GetByProductIdAsync(10, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(10, result.ProductId);
        }

        [Fact]
        public async Task GetByProductIdAsync_ReturnsNull_WhenNotFound()
        {
            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Inventory?)null);

            var result = await _service.GetByProductIdAsync(10, CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByProductIdAsync_Throws_WhenProductIdInvalid()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.GetByProductIdAsync(0, CancellationToken.None));
        }

        [Fact]
        public async Task GetLowStockAsync_ReturnsLowStockProducts()
        {
            var inventory = CreateInventory();
            inventory.AvailableStock = 5;

            _repositoryMock
                .Setup(r => r.GetLowStockAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Inventory> { inventory });

            var result = await _service.GetLowStockAsync(CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(5, result[0].AvailableStock);
            Assert.Equal(10, result[0].ReorderLevel);
        }

        [Fact]
        public async Task AdjustStockAsync_Add_IncreasesAvailableStock()
        {
            var inventory = CreateInventory();

            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(inventory);

            _repositoryMock
                .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var request = new StockAdjustmentDto
            {
                Operation = "Add",
                Quantity = 10
            };

            var result = await _service.AdjustStockAsync(
                10, request, CancellationToken.None);

            Assert.Equal(60, result.AvailableStock);
            _repositoryMock.Verify(
                r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task AdjustStockAsync_Reduce_DecreasesAvailableStock()
        {
            var inventory = CreateInventory();

            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(inventory);

            _repositoryMock
                .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var request = new StockAdjustmentDto
            {
                Operation = "Reduce",
                Quantity = 10
            };

            var result = await _service.AdjustStockAsync(
                10, request, CancellationToken.None);

            Assert.Equal(40, result.AvailableStock);
        }

        [Fact]
        public async Task AdjustStockAsync_Set_UpdatesAvailableStock()
        {
            var inventory = CreateInventory();

            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(inventory);

            _repositoryMock
                .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var request = new StockAdjustmentDto
            {
                Operation = "Set",
                Quantity = 75
            };

            var result = await _service.AdjustStockAsync(
                10, request, CancellationToken.None);

            Assert.Equal(75, result.AvailableStock);
        }

        [Fact]
        public async Task AdjustStockAsync_Set_AllowsZero()
        {
            var inventory = CreateInventory();

            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(inventory);

            _repositoryMock
                .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var request = new StockAdjustmentDto
            {
                Operation = "Set",
                Quantity = 0
            };

            var result = await _service.AdjustStockAsync(
                10, request, CancellationToken.None);

            Assert.Equal(0, result.AvailableStock);
        }

        [Theory]
        [InlineData("Add", 0)]
        [InlineData("Reduce", 0)]
        [InlineData("Add", -1)]
        [InlineData("Reduce", -1)]
        [InlineData("Set", -1)]
        public async Task AdjustStockAsync_RejectsInvalidQuantity(
            string operation,
            int quantity)
        {
            var request = new StockAdjustmentDto
            {
                Operation = operation,
                Quantity = quantity
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.AdjustStockAsync(
                    10, request, CancellationToken.None));
        }

        [Theory]
        [InlineData("Invalid")]
        [InlineData("Delete")]
        [InlineData("")]
        public async Task AdjustStockAsync_RejectsInvalidOperation(
            string operation)
        {
            var request = new StockAdjustmentDto
            {
                Operation = operation,
                Quantity = 10
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.AdjustStockAsync(
                    10, request, CancellationToken.None));
        }

        [Fact]
        public async Task AdjustStockAsync_RejectsReductionAboveAvailableStock()
        {
            var inventory = CreateInventory();

            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(inventory);

            var request = new StockAdjustmentDto
            {
                Operation = "Reduce",
                Quantity = 60
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.AdjustStockAsync(
                    10, request, CancellationToken.None));

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task AdjustStockAsync_Throws_WhenInventoryNotFound()
        {
            _repositoryMock
                .Setup(r => r.GetByProductIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Inventory?)null);

            var request = new StockAdjustmentDto
            {
                Operation = "Add",
                Quantity = 10
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.AdjustStockAsync(
                    10, request, CancellationToken.None));
        }

        [Fact]
        public async Task AdjustStockAsync_Throws_WhenProductIdInvalid()
        {
            var request = new StockAdjustmentDto
            {
                Operation = "Add",
                Quantity = 10
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.AdjustStockAsync(
                    0, request, CancellationToken.None));
        }
    }
}
