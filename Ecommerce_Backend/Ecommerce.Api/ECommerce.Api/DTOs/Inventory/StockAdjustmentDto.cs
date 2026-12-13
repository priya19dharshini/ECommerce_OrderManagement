
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Inventory
{
    public class StockAdjustmentDto
    {
        [Required]
        [RegularExpression("^(Add|Reduce|Set)$",
            ErrorMessage = "Operation must be Add, Reduce, or Set.")]
        public string Operation { get; set; } = string.Empty;

        [Range(0, int.MaxValue,
            ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }
    }
}
