
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class AdminOrderRepository : IAdminOrderRepository
{
    private readonly AppDbContext _context;

    public AdminOrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetAllOrdersAsync(
        string? status,
        CancellationToken cancellationToken)
    {
        var query = _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.OrderStatus == status);
        }

        return await query
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetOrderDetailsAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(
                o => o.OrderId == orderId,
                cancellationToken);
    }



    public async Task<bool> UpdateOrderStatusAsync(
        Order order,
        string newStatus,
        CancellationToken cancellationToken)
    {
        // Check whether this order is already tracked.
        var trackedOrder = _context.Orders.Local
            .FirstOrDefault(o => o.OrderId == order.OrderId);

        if (trackedOrder != null)
        {
            // Update only the order status.
            trackedOrder.OrderStatus = newStatus;
        }
        else
        {
            // Attach a new entity containing only the required fields.
            var orderToUpdate = new Order
            {
                OrderId = order.OrderId,
                OrderStatus = newStatus
            };

            _context.Orders.Attach(orderToUpdate);

            _context.Entry(orderToUpdate)
                .Property(o => o.OrderStatus)
                .IsModified = true;
        }

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }


}
