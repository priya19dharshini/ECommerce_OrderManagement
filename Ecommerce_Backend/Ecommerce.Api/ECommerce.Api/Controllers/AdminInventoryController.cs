
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/admin/inventory")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminInventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public AdminInventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("{productId:int}")]
        public async Task<IActionResult> GetByProductId(
            int productId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _inventoryService.GetByProductIdAsync(
                    productId, cancellationToken);

                if (result == null)
                    return NotFound("Inventory record not found.");

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock(
            CancellationToken cancellationToken)
        {
            var result = await _inventoryService.GetLowStockAsync(
                cancellationToken);

            return Ok(result);
        }

        [HttpPut("{productId:int}/adjust")]
        public async Task<IActionResult> AdjustStock(
            int productId,
            [FromBody] StockAdjustmentDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _inventoryService.AdjustStockAsync(
                    productId, request, cancellationToken);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
