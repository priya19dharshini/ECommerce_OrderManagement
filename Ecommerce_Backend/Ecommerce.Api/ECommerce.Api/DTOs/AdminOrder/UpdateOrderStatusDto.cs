
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.AdminOrder;

public class UpdateOrderStatusDto
{
    [Required]
    [MaxLength(20)]
    public string OrderStatus { get; set; } = string.Empty;
}
