
namespace ECommerce.Api.DTOs.Inventory
{
    public class LowStockResponseDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int AvailableStock { get; set; }

        public int ReorderLevel { get; set; }
    }
}
