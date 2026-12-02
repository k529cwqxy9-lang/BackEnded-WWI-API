using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces;

public interface IOrderService
{
    Task<OrderSummaryDTO?> FindOrderAsync(int customerId, int orderId, CancellationToken cancellationToken = default);

    Task<OrderDetailsDTO?> GetOrderDetailsAsync(int customerId, int orderId, CancellationToken cancellationToken = default);
}
