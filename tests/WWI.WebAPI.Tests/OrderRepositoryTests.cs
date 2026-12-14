using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories;
using Xunit;

namespace WWI.WebAPI.Tests;

public class OrderRepositoryTests
{
    [Theory]
    [InlineData(71370, true)]
    [InlineData(73594, false)]
    [InlineData(999999, false)]
    public async Task EveryLookupRestrictsOrdersToTheCustomer(int orderId, bool expectedMatch)
    {
        var options = new DbContextOptionsBuilder<WideWorldContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new WideWorldContext(options);
        context.Orders.AddRange(
            new Order { OrderId = 71370, CustomerId = 11 },
            new Order { OrderId = 73594, CustomerId = 552 });
        await context.SaveChangesAsync();
        var repository = new OrderRepository(context);

        Assert.Equal(expectedMatch, await repository.FindOrderAsync(11, orderId) != null);
        Assert.Equal(expectedMatch, await repository.GetOrderDetailsAsync(11, orderId) != null);
        Assert.Equal(expectedMatch, await repository.GetOrderDeliveryAsync(11, orderId) != null);
    }

    [Fact]
    public async Task GetOrderDetailsIncludesOrderLines()
    {
        var options = new DbContextOptionsBuilder<WideWorldContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

        await using var context = new WideWorldContext(options);

        context.Orders.Add(new Order
        {
            OrderId = 71370,
            CustomerId = 11,
            OrderLines = new List<OrderLine>
            {
                new() { OrderLineId = 1, Description = "Test item", Quantity = 10 }
            }
        });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new OrderRepository(context);
        var result = await repository.GetOrderDetailsAsync(11, 71370);

        Assert.NotNull(result);
        var line = Assert.Single(result.OrderLines);
        Assert.Equal("Test item", line.Description);
        Assert.Equal(10, line.Quantity);
    }

    [Fact]
    public async Task GetOrderDeliveryIncludesInvoices()
    {
        var options = new DbContextOptionsBuilder<WideWorldContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

        await using var context = new WideWorldContext(options);

        context.Orders.Add(new Order
        {
            OrderId = 71370,
            CustomerId = 11,
            Invoices = new List<Invoice>
            {
                new()
                {
                    InvoiceId = 1,
                    CustomerId = 11,
                    ConfirmedDeliveryTime = new DateTime(2016, 4, 29)
                }
            }
        });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new OrderRepository(context);
        var result = await repository.GetOrderDeliveryAsync(11, 71370);

        Assert.NotNull(result);
        var invoice = Assert.Single(result.Invoices);
        Assert.Equal(1, invoice.InvoiceId);
        Assert.Equal(new DateTime(2016, 4, 29), invoice.ConfirmedDeliveryTime);
    }
}
