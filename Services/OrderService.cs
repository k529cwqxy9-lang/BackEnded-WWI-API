using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderSummaryDTO?> FindOrderAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.FindOrderAsync(customerId, orderId, cancellationToken);
        if (order == null)
        {
            return null;
        }

        return new OrderSummaryDTO
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate
        };
    }

    public async Task<OrderDetailsDTO?> GetOrderDetailsAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetOrderDetailsAsync(customerId, orderId, cancellationToken);
        if (order == null)
        {
            return null;
        }

        return new OrderDetailsDTO
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            OrderLines = order.OrderLines.OrderBy(line => line.OrderLineId)
                .Select(line => new OrderLineDTO
                {
                    Description = line.Description,
                    Quantity = line.Quantity
                }).ToList()
        };
    }
}
