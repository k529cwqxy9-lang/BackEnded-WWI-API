using WWI.WebAPI.Models;
using WWI.WebAPI.Services;
using Xunit;

namespace WWI.WebAPI.Tests;

public class OrderServiceTests
{
    [Fact]
    public async Task FindOrderReturnsOrderSummary()
    {
        var order = new Order
        {
            OrderId = 71370,
            CustomerId = 11,
            OrderDate = new DateOnly(2016, 4, 28)
        };

        var service = new OrderService(new StubOrderRepository(order));

        var result = await service.FindOrderAsync(11, 71370);

        Assert.NotNull(result);
        Assert.Equal(71370, result.OrderId);
        Assert.Equal(new DateOnly(2016, 4, 28), result.OrderDate);
    }

    [Fact]
    public async Task GetOrderDetailsReturnsSortedOrderLines()
    {
        var order = new Order
        {
            OrderId = 71370,
            CustomerId = 11,
            OrderDate = new DateOnly(2016, 4, 28),
            OrderLines = new List<OrderLine>
            {
                new() { OrderLineId = 2, Description = "Second item", Quantity = 20 },
                new() { OrderLineId = 1, Description = "First item", Quantity = 10 }
            }
        };

        var service = new OrderService(new StubOrderRepository(order));

        var result = await service.GetOrderDetailsAsync(11, 71370);

        Assert.NotNull(result);
        Assert.Equal(71370, result.OrderId);
        Assert.Equal(new DateOnly(2016, 4, 28), result.OrderDate);
        Assert.Equal(2, result.OrderLines.Count);
        Assert.Equal("First item", result.OrderLines[0].Description);
        Assert.Equal(10, result.OrderLines[0].Quantity);
        Assert.Equal("Second item", result.OrderLines[1].Description);
        Assert.Equal(20, result.OrderLines[1].Quantity);
    }

    [Fact]
    public async Task MissingOrderReturnsNull()
    {
        var service = new OrderService(new StubOrderRepository(null));

        Assert.Null(await service.FindOrderAsync(11, 999999));
        Assert.Null(await service.GetOrderDetailsAsync(11, 999999));
    }
}
