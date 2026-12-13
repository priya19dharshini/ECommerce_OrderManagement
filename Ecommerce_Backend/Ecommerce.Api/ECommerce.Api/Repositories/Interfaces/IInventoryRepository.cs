
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces
{
    public interface IInventoryRepository
    {
        Task<List<Inventory>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<Inventory?> GetByProductIdAsync(
            int productId,
            CancellationToken cancellationToken);

        Task<List<Inventory>> GetLowStockAsync(
            CancellationToken cancellationToken);

        Task<bool> SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}
