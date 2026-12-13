
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get customer's cart with products.
    public async Task<Cart?> GetCartWithItemsAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(
                c => c.UserId == userId,
                cancellationToken);
    }

    // Get inventory for a product.
    public async Task<Inventory?> GetInventoryByProductIdAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        return await _context.Inventory
            .FirstOrDefaultAsync(
                i => i.ProductId == productId,
                cancellationToken);
    }

    // Atomic stock reduction.
    public async Task<bool> TryReduceInventoryAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        var affectedRows = await _context.Inventory
            .Where(i =>
                i.ProductId == productId &&
                i.AvailableStock >= quantity)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        i => i.AvailableStock,
                        i => i.AvailableStock - quantity)
                    .SetProperty(
                        i => i.LastUpdated,
                        DateTime.UtcNow),
                cancellationToken);

        return affectedRows == 1;
    }

    // Add order.
    public async Task AddOrderAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        await _context.Orders.AddAsync(
            order,
            cancellationToken);
    }

    // Add payment.
    public async Task AddPaymentAsync(
        Payment payment,
        CancellationToken cancellationToken)
    {
        await _context.Payments.AddAsync(
            payment,
            cancellationToken);
    }

    // Clear purchased cart items.
    public Task ClearCartAsync(
        Cart cart,
        CancellationToken cancellationToken)
    {
        _context.CartItems.RemoveRange(cart.CartItems);

        return Task.CompletedTask;
    }

    // Get all orders belonging to a customer.
    public async Task<List<Order>> GetOrderHistoryAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payments)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }

    // Get a specific order belonging to a customer.
    public async Task<Order?> GetOrderDetailsAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o =>
                o.OrderId == orderId &&
                o.UserId == userId)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // Save changes.
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    // Begin transaction.
    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken)
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException(
                "A transaction is already active.");
        }

        _transaction = await _context.Database
            .BeginTransactionAsync(cancellationToken);
    }

    // Commit transaction.
    public async Task CommitTransactionAsync(
        CancellationToken cancellationToken)
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException(
                "No active transaction to commit.");
        }

        try
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    // Rollback transaction.
    public async Task RollbackTransactionAsync(
        CancellationToken cancellationToken)
    {
        if (_transaction == null)
        {
            return;
        }

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}
