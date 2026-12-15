using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using WWI.WebAPI.Data;
using WWI.WebAPI.Repositories;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services;
using WWI.WebAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "BackEnded WWI API",
    Version = "v1",
    Description = "Order search and delivery confirmation for the configured demonstration customer."
}));
builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("WWIConString")
    ?? throw new InvalidOperationException("The WWI connection string is missing.");
builder.Services.AddDbContext<WideWorldContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IStockItemRepository, StockItemRepository>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IStockItemService, StockItemService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddControllers();

var app = builder.Build();
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/dbtest", async (WideWorldContext db, ILogger<Program> logger) =>
{
    try
    {
        await db.Database.ExecuteSqlRawAsync("SELECT 1;");
        return Results.Ok(new { Database = "Connected" });
    }
    catch (Exception exception)
    {
        logger.LogError(exception, "The database connection check failed.");
        return Results.Problem("Database connection failed.", statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.Run();

public partial class Program { }
