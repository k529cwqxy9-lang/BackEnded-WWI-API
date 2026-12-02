using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IOrderRepository _orderRepository;

    public DeliveryService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<DeliveryDTO?> GetOrderDeliveryAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetOrderDeliveryAsync(customerId, orderId, cancellationToken);
        if (order == null)
        {
            return null;
        }

        var delivered = order.Invoices.Count > 0
            && order.Invoices.All(invoice => invoice.ConfirmedDeliveryTime.HasValue);

        return new DeliveryDTO
        {
            OrderId = order.OrderId,
            Status = delivered ? "Delivered" : "Delivery not confirmed.",
            ConfirmedDeliveryDate = delivered
                ? DateOnly.FromDateTime(order.Invoices.Max(invoice => invoice.ConfirmedDeliveryTime)!.Value)
                : null,
            ExpectedDeliveryDate = delivered ? null : order.ExpectedDeliveryDate
        };
    }
}
