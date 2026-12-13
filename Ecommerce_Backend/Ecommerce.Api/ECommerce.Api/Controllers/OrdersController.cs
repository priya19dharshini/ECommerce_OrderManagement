
using System.Security.Claims;
using ECommerce.Api.DTOs.Order;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // Checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        [FromBody] CheckoutRequestDto request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new
            {
                message = "Invalid customer authentication."
            });
        }

        try
        {
            var result = await _orderService.CheckoutAsync(
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new
            {
                message = ex.Message
            });
        }
    }

    // Get customer's order history
    [HttpGet]
    public async Task<IActionResult> GetOrderHistory(
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new
            {
                message = "Invalid customer authentication."
            });
        }

        var orders = await _orderService.GetOrderHistoryAsync(
            userId,
            cancellationToken);

        return Ok(orders);
    }

    // Get details of a specific order
    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetOrderDetails(
        int orderId,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new
            {
                message = "Invalid customer authentication."
            });
        }

        if (orderId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid order ID."
            });
        }

        var order = await _orderService.GetOrderDetailsAsync(
            userId,
            orderId,
            cancellationToken);

        if (order == null)
        {
            return NotFound(new
            {
                message = "Order not found."
            });
        }

        return Ok(order);
    }
}
