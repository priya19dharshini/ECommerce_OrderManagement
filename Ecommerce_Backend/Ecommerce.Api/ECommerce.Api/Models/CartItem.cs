
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        public int CartId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        // Navigation properties
        public Cart? Cart { get; set; }

        public Product? Product { get; set; }
    }
}
