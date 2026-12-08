
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Category;

public class CategoryUpdateDto
{
    [Required]
    [MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }
}
