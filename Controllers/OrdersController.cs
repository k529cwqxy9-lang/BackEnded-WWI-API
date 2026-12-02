using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IDeliveryService _deliveryService;
    private readonly int _customerId;

    public OrdersController(IOrderService orderService, IDeliveryService deliveryService, IConfiguration configuration)
    {
        _orderService = orderService;
        _deliveryService = deliveryService;
        // the lab uses one demonstration account
        _customerId = configuration.GetValue<int>("DemoCustomerId", 11);
    }

    [HttpGet]
    [ProducesResponseType(typeof(OrderSummaryDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderSummaryDTO>> FindOrder([FromQuery, BindRequired, Range(1, int.MaxValue)] int orderId, CancellationToken cancellationToken)
    {
        var order = await _orderService.FindOrderAsync(_customerId, orderId, cancellationToken);
        if (order == null)
        {
            return NotFound(new { Message = "No matching order found." });
        }

        return Ok(order);
    }

    [HttpGet("{orderId}")]
    [ProducesResponseType(typeof(OrderDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailsDTO>> GetOrderDetails([Range(1, int.MaxValue)] int orderId, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetOrderDetailsAsync(_customerId, orderId, cancellationToken);
        if (order == null)
        {
            return NotFound(new { Message = "No matching order found." });
        }

        return Ok(order);
    }

    [HttpGet("{orderId}/delivery")]
    [ProducesResponseType(typeof(DeliveryDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeliveryDTO>> GetOrderDelivery([Range(1, int.MaxValue)] int orderId, CancellationToken cancellationToken)
    {
        var delivery = await _deliveryService.GetOrderDeliveryAsync(_customerId, orderId, cancellationToken);
        if (delivery == null)
        {
            return NotFound(new { Message = "No matching order found." });
        }

        return Ok(delivery);
    }
}
