
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetCategoryCount(
            CancellationToken cancellationToken)
        {
            var count = await _context.Categories
                .AsNoTracking()
                .CountAsync(cancellationToken);

            return Ok(new
            {
                totalCategories = count
            });
        }
    }
}
