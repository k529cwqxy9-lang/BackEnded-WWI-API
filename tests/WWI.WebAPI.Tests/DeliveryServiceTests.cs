using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services;
using Xunit;

namespace WWI.WebAPI.Tests;

public class DeliveryServiceTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public async Task DeliveryRequiresEveryInvoiceToHaveConfirmation(int scenario, bool delivered)
    {
        var order = new Order
        {
            OrderId = 71370,
            CustomerId = 11,
            ExpectedDeliveryDate = new DateOnly(2016, 4, 29)
        };
        if (scenario > 0)
        {
            order.Invoices.Add(new Invoice { ConfirmedDeliveryTime = null });
        }
        if (scenario >= 2)
        {
            order.Invoices.Clear();
            order.Invoices.Add(new Invoice { ConfirmedDeliveryTime = new DateTime(2016, 4, 29, 14, 55, 0) });
            order.Invoices.Add(new Invoice { ConfirmedDeliveryTime = new DateTime(2016, 4, 30, 9, 0, 0) });
        }
        if (scenario == 3)
        {
            order.Invoices.Add(new Invoice { ConfirmedDeliveryTime = null });
        }
        var service = new DeliveryService(new StubOrderRepository(order));

        var result = await service.GetOrderDeliveryAsync(11, 71370);

        Assert.NotNull(result);
        Assert.Equal(delivered ? "Delivered" : "Delivery not confirmed.", result.Status);
        Assert.Equal(delivered ? new DateOnly(2016, 4, 30) : (DateOnly?)null, result.ConfirmedDeliveryDate);
        Assert.Equal(delivered ? (DateOnly?)null : order.ExpectedDeliveryDate, result.ExpectedDeliveryDate);
    }

    [Fact]
    public async Task MissingOrderDoesNotProduceDeliveryInformation()
    {
        var service = new DeliveryService(new StubOrderRepository(null));

        Assert.Null(await service.GetOrderDeliveryAsync(11, 999999));
    }

    [Fact]
    public async Task SingleConfirmedInvoiceMarksOrderAsDelivered()
    {
        var order = new Order
        {
            OrderId = 71370,
            CustomerId = 11,
            ExpectedDeliveryDate = new DateOnly(2016, 4, 29)
        };

        order.Invoices.Add(new Invoice
        {
            ConfirmedDeliveryTime = new DateTime(2016, 4, 29, 14, 55, 0)
        });

        var service = new DeliveryService(new StubOrderRepository(order));

        var result = await service.GetOrderDeliveryAsync(11, 71370);

        Assert.NotNull(result);
        Assert.Equal(71370, result.OrderId);
        Assert.Equal("Delivered", result.Status);
        Assert.Equal(new DateOnly(2016, 4, 29), result.ConfirmedDeliveryDate);
        Assert.Null(result.ExpectedDeliveryDate);
    }
}

internal class StubOrderRepository : IOrderRepository
{
    private readonly Order? _order;

    public StubOrderRepository(Order? order)
    {
        _order = order;
    }

    public Task<Order?> FindOrderAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_order);
    }

    public Task<Order?> GetOrderDetailsAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_order);
    }

    public Task<Order?> GetOrderDeliveryAsync(int customerId, int orderId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_order);
    }
}
