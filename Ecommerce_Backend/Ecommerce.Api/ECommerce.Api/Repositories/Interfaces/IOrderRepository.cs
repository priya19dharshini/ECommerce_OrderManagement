
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<Cart?> GetCartWithItemsAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<Inventory?> GetInventoryByProductIdAsync(
        int productId,
        CancellationToken cancellationToken);

    Task<bool> TryReduceInventoryAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken);

    Task AddOrderAsync(
        Order order,
        CancellationToken cancellationToken);

    Task AddPaymentAsync(
        Payment payment,
        CancellationToken cancellationToken);

    Task ClearCartAsync(
        Cart cart,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);

    Task BeginTransactionAsync(
        CancellationToken cancellationToken);

    Task CommitTransactionAsync(
        CancellationToken cancellationToken);

    Task RollbackTransactionAsync(
        CancellationToken cancellationToken);
}
