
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

    public async Task AddOrderAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        await _context.Orders.AddAsync(
            order,
            cancellationToken);
    }

    public async Task AddPaymentAsync(
        Payment payment,
        CancellationToken cancellationToken)
    {
        await _context.Payments.AddAsync(
            payment,
            cancellationToken);
    }

    public Task ClearCartAsync(
        Cart cart,
        CancellationToken cancellationToken)
    {
        _context.CartItems.RemoveRange(cart.CartItems);

        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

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
