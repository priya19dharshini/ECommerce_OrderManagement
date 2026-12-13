
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Order;

public class CheckoutRequestDto
{
    [Required]
    [MaxLength(500)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;
}
