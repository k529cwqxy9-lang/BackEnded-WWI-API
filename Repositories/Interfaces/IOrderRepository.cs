using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<Order?> FindOrderAsync(int customerId, int orderId, CancellationToken cancellationToken = default);

    Task<Order?> GetOrderDetailsAsync(int customerId, int orderId, CancellationToken cancellationToken = default);

    Task<Order?> GetOrderDeliveryAsync(int customerId, int orderId, CancellationToken cancellationToken = default);
}
