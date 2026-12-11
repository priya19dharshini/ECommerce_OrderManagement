
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // GET: api/products
    // Public access - Product search, filters, sorting and pagination
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] ProductQueryDto query,
        CancellationToken cancellationToken)
    {
        if (query.MinPrice.HasValue &&
            query.MaxPrice.HasValue &&
            query.MinPrice > query.MaxPrice)
        {
            return BadRequest(new
            {
                message = "Minimum price cannot be greater than maximum price."
            });
        }

        if (!string.IsNullOrWhiteSpace(query.SortBy) &&
            !query.SortBy.Equals("Price", StringComparison.OrdinalIgnoreCase) &&
            !query.SortBy.Equals("ProductName", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "SortBy must be Price or ProductName."
            });
        }

        if (!string.IsNullOrWhiteSpace(query.SortOrder) &&
            !query.SortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
            !query.SortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "SortOrder must be asc or desc."
            });
        }

        var result = await _service.SearchAsync(
            query, cancellationToken);

        return Ok(result);
    }

    // GET: api/products/{id}
    // Public access
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _service.GetByIdAsync(
            id, cancellationToken);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(product);
    }

    // POST: api/products
    // Admin only
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] ProductCreateDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await _service.CreateAsync(
                dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.ProductId },
                product);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/products/{id}
    // Admin only
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] ProductUpdateDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var product = await _service.UpdateAsync(
                id, dto, cancellationToken);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            return Ok(product);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/products/{id}
    // Admin only
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteAsync(
            id, cancellationToken);

        if (!deleted)
            return NotFound(new { message = "Product not found." });

        return NoContent();
    }
}
