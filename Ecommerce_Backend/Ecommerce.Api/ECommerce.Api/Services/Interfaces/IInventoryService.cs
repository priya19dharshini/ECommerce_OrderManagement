
using ECommerce.Api.DTOs.Inventory;

namespace ECommerce.Api.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<List<InventoryResponseDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<InventoryResponseDto?> GetByProductIdAsync(
            int productId,
            CancellationToken cancellationToken);

        Task<List<LowStockResponseDto>> GetLowStockAsync(
            CancellationToken cancellationToken);

        Task<InventoryResponseDto> AdjustStockAsync(
            int productId,
            StockAdjustmentDto request,
            CancellationToken cancellationToken);
    }
}
