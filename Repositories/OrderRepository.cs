using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;

namespace WWI.WebAPI.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly WideWorldContext _context;

    public OrderRepository(WideWorldContext context)
    {
        _context = context;
    }

    public Task<Order?> FindOrderAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        return _context.Orders.AsNoTracking()
            .SingleOrDefaultAsync(order => order.CustomerId == customerId && order.OrderId == orderId, cancellationToken);
    }

    public Task<Order?> GetOrderDetailsAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        return _context.Orders.AsNoTracking()
            .Include(order => order.OrderLines)
            .SingleOrDefaultAsync(order => order.CustomerId == customerId && order.OrderId == orderId, cancellationToken);
    }

    public Task<Order?> GetOrderDeliveryAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        return _context.Orders.AsNoTracking()
            .Include(order => order.Invoices)
            .SingleOrDefaultAsync(order => order.CustomerId == customerId && order.OrderId == orderId, cancellationToken);
    }
}
