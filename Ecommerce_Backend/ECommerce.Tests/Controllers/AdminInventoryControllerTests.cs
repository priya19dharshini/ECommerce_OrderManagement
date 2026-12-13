
using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerce.Tests.Controllers
{
    public class AdminInventoryControllerTests
    {
        private readonly Mock<IInventoryService> _serviceMock;
        private readonly AdminInventoryController _controller;

        public AdminInventoryControllerTests()
        {
            _serviceMock = new Mock<IInventoryService>();
            _controller = new AdminInventoryController(_serviceMock.Object);
        }

        private static InventoryResponseDto CreateInventoryResponse()
        {
            return new InventoryResponseDto
            {
                InventoryId = 1,
                ProductId = 10,
                ProductName = "Laptop",
                Price = 50000,
                IsActive = true,
                AvailableStock = 50,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow
            };
        }

        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            _serviceMock
                .Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<InventoryResponseDto>
                {
                    CreateInventoryResponse()
                });

            var result = await _controller.GetAll(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<List<InventoryResponseDto>>(okResult.Value);

            Assert.Single(data);
        }

        [Fact]
        public async Task GetByProductId_ReturnsOk()
        {
            _serviceMock
                .Setup(s => s.GetByProductIdAsync(
                    10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(CreateInventoryResponse());

            var result = await _controller.GetByProductId(
                10, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetByProductId_ReturnsNotFound()
        {
            _serviceMock
                .Setup(s => s.GetByProductIdAsync(
                    10, It.IsAny<CancellationToken>()))
                .ReturnsAsync((InventoryResponseDto?)null);

            var result = await _controller.GetByProductId(
                10, CancellationToken.None);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetByProductId_ReturnsBadRequest_WhenInvalidId()
        {
            _serviceMock
                .Setup(s => s.GetByProductIdAsync(
                    0, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ArgumentException("Invalid product ID."));

            var result = await _controller.GetByProductId(
                0, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetLowStock_ReturnsOk()
        {
            _serviceMock
                .Setup(s => s.GetLowStockAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<LowStockResponseDto>
                {
                    new()
                    {
                        ProductId = 10,
                        ProductName = "Laptop",
                        AvailableStock = 5,
                        ReorderLevel = 10
                    }
                });

            var result = await _controller.GetLowStock(CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Theory]
        [InlineData("Add", 10)]
        [InlineData("Reduce", 10)]
        [InlineData("Set", 75)]
        public async Task AdjustStock_ReturnsOk(
            string operation,
            int quantity)
        {
            _serviceMock
                .Setup(s => s.AdjustStockAsync(
                    10,
                    It.IsAny<StockAdjustmentDto>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(CreateInventoryResponse());

            var request = new StockAdjustmentDto
            {
                Operation = operation,
                Quantity = quantity
            };

            var result = await _controller.AdjustStock(
                10, request, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task AdjustStock_ReturnsBadRequest_WhenInvalidOperation()
        {
            _serviceMock
                .Setup(s => s.AdjustStockAsync(
                    10,
                    It.IsAny<StockAdjustmentDto>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ArgumentException("Invalid operation."));

            var request = new StockAdjustmentDto
            {
                Operation = "Invalid",
                Quantity = 10
            };

            var result = await _controller.AdjustStock(
                10, request, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task AdjustStock_ReturnsBadRequest_WhenInventoryNotFound()
        {
            _serviceMock
                .Setup(s => s.AdjustStockAsync(
                    10,
                    It.IsAny<StockAdjustmentDto>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException(
                    "Inventory record not found."));

            var request = new StockAdjustmentDto
            {
                Operation = "Add",
                Quantity = 10
            };

            var result = await _controller.AdjustStock(
                10, request, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
