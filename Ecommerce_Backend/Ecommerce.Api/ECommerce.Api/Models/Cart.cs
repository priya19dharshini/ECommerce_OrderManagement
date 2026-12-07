
using ECommerce.Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public User? User { get; set; }

        public ICollection<CartItem> CartItems { get; set; }
            = new List<CartItem>();
    }
}
