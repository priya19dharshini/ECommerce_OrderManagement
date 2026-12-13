
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IOrderRepository
{
    // Checkout methods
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

    // Order history and details
    Task<List<Order>> GetOrderHistoryAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<Order?> GetOrderDetailsAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken);

    // Save changes
    Task SaveChangesAsync(
        CancellationToken cancellationToken);

    // Transaction methods
    Task BeginTransactionAsync(
        CancellationToken cancellationToken);

    Task CommitTransactionAsync(
        CancellationToken cancellationToken);

    Task RollbackTransactionAsync(
        CancellationToken cancellationToken);

    Task<Order?> GetOrderForCancellationAsync(
    int userId,
    int orderId,
    CancellationToken cancellationToken);

    Task<bool> TryCancelOrderAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken);

    Task<bool> RestoreInventoryAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken);
}
