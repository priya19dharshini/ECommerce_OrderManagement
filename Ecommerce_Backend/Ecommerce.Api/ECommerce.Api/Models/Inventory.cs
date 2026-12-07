
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public int AvailableStock { get; set; }

        public int ReorderLevel { get; set; }

        public DateTime LastUpdated { get; set; }

        // Navigation property
        public Product? Product { get; set; }
    }
}
