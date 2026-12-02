using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces;

public interface IDeliveryService
{
    Task<DeliveryDTO?> GetOrderDeliveryAsync(int customerId, int orderId, CancellationToken cancellationToken = default);
}
