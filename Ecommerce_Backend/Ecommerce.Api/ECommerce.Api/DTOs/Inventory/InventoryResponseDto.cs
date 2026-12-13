
namespace ECommerce.Api.DTOs.Inventory
{
    public class InventoryResponseDto
    {
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public int AvailableStock { get; set; }

        public int ReorderLevel { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}
