
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly AppDbContext _context;

        public InventoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Inventory>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Inventory
                .AsNoTracking()
                .Include(i => i.Product)
                .OrderBy(i => i.Product!.ProductName)
                .ToListAsync(cancellationToken);
        }

        public async Task<Inventory?> GetByProductIdAsync(
            int productId,
            CancellationToken cancellationToken)
        {
            return await _context.Inventory
                .Include(i => i.Product)
                .FirstOrDefaultAsync(
                    i => i.ProductId == productId,
                    cancellationToken);
        }

        public async Task<List<Inventory>> GetLowStockAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Inventory
                .AsNoTracking()
                .Include(i => i.Product)
                .Where(i => i.AvailableStock <= i.ReorderLevel)
                .OrderBy(i => i.AvailableStock)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
