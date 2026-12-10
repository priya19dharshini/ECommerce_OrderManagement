
using ECommerce.Api.DTOs.Category;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    // GET: api/categories
    // Public access
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var categories = await _service.GetAllAsync(cancellationToken);
        return Ok(categories);
    }

    // GET: api/categories/{id}
    // Public access
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _service.GetByIdAsync(
            id, cancellationToken);

        if (category == null)
            return NotFound(new { message = "Category not found." });

        return Ok(category);
    }

    // GET: api/categories/count
    // Public access
    [HttpGet("count")]
    public async Task<IActionResult> GetCount(
        CancellationToken cancellationToken)
    {
        var count = await _service.GetCountAsync(cancellationToken);

        return Ok(new { totalCategories = count });
    }

    // POST: api/categories
    // Admin only
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CategoryCreateDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var category = await _service.CreateAsync(
                dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.CategoryId },
                category);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/categories/{id}
    // Admin only
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] CategoryUpdateDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var category = await _service.UpdateAsync(
                id, dto, cancellationToken);

            if (category == null)
                return NotFound(new { message = "Category not found." });

            return Ok(category);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/categories/{id}
    // Admin only
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _service.DeleteAsync(
                id, cancellationToken);

            if (!deleted)
                return NotFound(new { message = "Category not found." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
