
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryService(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public async Task<List<InventoryResponseDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var inventory = await _inventoryRepository.GetAllAsync(
                cancellationToken);

            return inventory.Select(MapToResponse).ToList();
        }

        public async Task<InventoryResponseDto?> GetByProductIdAsync(
            int productId,
            CancellationToken cancellationToken)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            var inventory = await _inventoryRepository.GetByProductIdAsync(
                productId,
                cancellationToken);

            return inventory == null ? null : MapToResponse(inventory);
        }

        public async Task<List<LowStockResponseDto>> GetLowStockAsync(
            CancellationToken cancellationToken)
        {
            var inventory = await _inventoryRepository.GetLowStockAsync(
                cancellationToken);

            return inventory.Select(i => new LowStockResponseDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product?.ProductName ?? string.Empty,
                AvailableStock = i.AvailableStock,
                ReorderLevel = i.ReorderLevel
            }).ToList();
        }

        public async Task<InventoryResponseDto> AdjustStockAsync(
            int productId,
            StockAdjustmentDto request,
            CancellationToken cancellationToken)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            if (request == null)
                throw new ArgumentException("Stock adjustment is required.");

            var operation = request.Operation?.Trim();

            if (operation != "Add" &&
                operation != "Reduce" &&
                operation != "Set")
            {
                throw new ArgumentException(
                    "Operation must be Add, Reduce, or Set.");
            }

            if (request.Quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            if (operation != "Set" && request.Quantity <= 0)
                throw new ArgumentException(
                    "Add and Reduce quantities must be greater than zero.");

            var inventory = await _inventoryRepository.GetByProductIdAsync(
                productId,
                cancellationToken);

            if (inventory == null)
                throw new InvalidOperationException(
                    "Inventory record not found.");

            switch (operation)
            {
                case "Add":
                    inventory.AvailableStock = checked(
                        inventory.AvailableStock + request.Quantity);
                    break;

                case "Reduce":
                    if (request.Quantity > inventory.AvailableStock)
                    {
                        throw new InvalidOperationException(
                            "Insufficient stock to reduce.");
                    }

                    inventory.AvailableStock -= request.Quantity;
                    break;

                case "Set":
                    inventory.AvailableStock = request.Quantity;
                    break;
            }

            inventory.LastUpdated = DateTime.UtcNow;

            await _inventoryRepository.SaveChangesAsync(
                cancellationToken);

            return MapToResponse(inventory);
        }

        private static InventoryResponseDto MapToResponse(Inventory inventory)
        {
            return new InventoryResponseDto
            {
                InventoryId = inventory.InventoryId,
                ProductId = inventory.ProductId,
                ProductName = inventory.Product?.ProductName ?? string.Empty,
                Price = inventory.Product?.Price ?? 0,
                IsActive = inventory.Product?.IsActive ?? false,
                AvailableStock = inventory.AvailableStock,
                ReorderLevel = inventory.ReorderLevel,
                LastUpdated = inventory.LastUpdated
            };
        }
    }
}
