
namespace ECommerce.Api.DTOs.Cart;

public class CartItemResponseDto
{
    public int CartItemId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal Subtotal { get; set; }

    public int AvailableStock { get; set; }
}
