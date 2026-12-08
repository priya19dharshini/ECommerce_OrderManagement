
namespace ECommerce.Api.DTOs.Product;

public class ProductResponseDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public bool IsActive { get; set; }
}
