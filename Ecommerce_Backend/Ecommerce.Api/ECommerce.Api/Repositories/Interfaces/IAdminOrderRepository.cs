
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IAdminOrderRepository
{
    // Retrieve all orders, optionally filtered by status
    Task<List<Order>> GetAllOrdersAsync(
        string? status,
        CancellationToken cancellationToken);

    // Retrieve one order with customer, items and payment details
    Task<Order?> GetOrderDetailsAsync(
        int orderId,
        CancellationToken cancellationToken);

    // Update an existing order status
    Task<bool> UpdateOrderStatusAsync(
        Order order,
        string newStatus,
        CancellationToken cancellationToken);
}
