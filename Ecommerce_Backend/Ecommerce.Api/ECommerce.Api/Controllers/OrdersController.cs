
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

    // ==========================================
    // CHECKOUT
    // ==========================================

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

    // ==========================================
    // ORDER HISTORY
    // ==========================================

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

    // ==========================================
    // ORDER DETAILS
    // ==========================================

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

    // ==========================================
    // CANCEL ORDER
    // ==========================================

    [HttpPost("{orderId:int}/cancel")]
    public async Task<IActionResult> CancelOrder(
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

        try
        {
            var result = await _orderService.CancelOrderAsync(
                userId,
                orderId,
                cancellationToken);

            if (!result)
            {
                return Conflict(new
                {
                    message = "Unable to cancel this order."
                });
            }

            return Ok(new
            {
                message = "Order cancelled successfully. Refund status updated where applicable."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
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
}
