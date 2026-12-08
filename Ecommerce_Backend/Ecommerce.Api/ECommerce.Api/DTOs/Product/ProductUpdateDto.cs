
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Product;

public class ProductUpdateDto
{
    [Required]
    [MaxLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public bool IsActive { get; set; }
}
