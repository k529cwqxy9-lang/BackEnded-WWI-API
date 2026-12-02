using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories;
using WWI.WebAPI.Repositories.Interfaces;
using Xunit;

namespace WWI.WebAPI.Tests;

public class OrdersApiTests : IClassFixture<OrderApiFactory>
{
    private readonly HttpClient _client;

    public OrdersApiTests(OrderApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/api/orders")]
    [InlineData("/api/orders?orderId=")]
    [InlineData("/api/orders?orderId=abc")]
    [InlineData("/api/orders?orderId=0")]
    [InlineData("/api/orders?orderId=-1")]
    [InlineData("/api/orders/-1")]
    [InlineData("/api/orders/abc/delivery")]
    public async Task InvalidOrderNumbersReturnBadRequest(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/orders?orderId=")]
    [InlineData("/api/orders/")]
    [InlineData("/api/orders/", "/delivery")]
    public async Task MissingAndOtherCustomerOrdersHaveTheSameResponse(string prefix, string suffix = "")
    {
        var otherCustomer = await _client.GetAsync(prefix + "73594" + suffix);
        var missing = await _client.GetAsync(prefix + "999999" + suffix);

        Assert.Equal(HttpStatusCode.NotFound, otherCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(await missing.Content.ReadAsStringAsync(), await otherCustomer.Content.ReadAsStringAsync());
        Assert.Contains("No matching order found.", await missing.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task DetailsOnlyExposeTheFieldsNeededByTheMockup()
    {
        var response = await _client.GetAsync("/api/orders/71370");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Test item", body);
        Assert.Contains("\"quantity\":10", body);
        Assert.DoesNotContain("InternalComments", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("LastEditedBy", body, StringComparison.OrdinalIgnoreCase);
    }
}

public class OrderApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("DemoCustomerId", "11");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IOrderRepository>();
            services.AddSingleton<IOrderRepository>(_ =>
            {
                var options = new DbContextOptionsBuilder<WideWorldContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
                var context = new WideWorldContext(options);
                context.Orders.AddRange(
                    new Order
                    {
                        OrderId = 71370,
                        CustomerId = 11,
                        OrderDate = new DateOnly(2016, 4, 28),
                        OrderLines = new List<OrderLine>
                        {
                            new() { OrderLineId = 1, Description = "Test item", Quantity = 10 }
                        }
                    },
                    new Order { OrderId = 73594, CustomerId = 552 });
                context.SaveChanges();
                return new OrderRepository(context);
            });
        });
    }
}
