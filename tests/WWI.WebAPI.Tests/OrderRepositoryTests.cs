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
}
