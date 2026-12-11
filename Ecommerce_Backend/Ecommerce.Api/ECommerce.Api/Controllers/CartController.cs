
using System.Security.Claims;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }

    // GET: api/cart
    // Customer only - View cart
    [HttpGet]
    public async Task<IActionResult> GetCart(
        CancellationToken cancellationToken)
    {
        try
        {
            int userId = GetCurrentUserId();

            var cart = await _service.GetCartAsync(
                userId, cancellationToken);

            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // POST: api/cart/items
    // Customer only - Add product to cart
    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        [FromBody] AddCartItemDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            int userId = GetCurrentUserId();

            var cart = await _service.AddItemAsync(
                userId, dto, cancellationToken);

            return Ok(cart);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // PUT: api/cart/items/{productId}
    // Customer only - Update product quantity
    [HttpPut("items/{productId:int}")]
    public async Task<IActionResult> UpdateItem(
        int productId,
        [FromBody] UpdateCartItemDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            int userId = GetCurrentUserId();

            var cart = await _service.UpdateItemAsync(
                userId,
                productId,
                dto,
                cancellationToken);

            if (cart == null)
            {
                return NotFound(new
                {
                    message = "Cart item not found."
                });
            }

            return Ok(cart);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // DELETE: api/cart/items/{productId}
    // Customer only - Remove product
    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> RemoveItem(
        int productId,
        CancellationToken cancellationToken)
    {
        int userId = GetCurrentUserId();

        bool removed = await _service.RemoveItemAsync(
            userId, productId, cancellationToken);

        if (!removed)
        {
            return NotFound(new
            {
                message = "Cart item not found."
            });
        }

        return NoContent();
    }

    // Read authenticated user's ID from JWT claims.
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            throw new UnauthorizedAccessException(
                "Invalid or missing user ID in authentication token.");
        }

        return userId;
    }
}
