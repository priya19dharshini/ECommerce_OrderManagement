
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Category;

public class CategoryCreateDto
{
	[Required]
	[MaxLength(100)]
	public string CategoryName { get; set; } = string.Empty;

	[MaxLength(500)]
	public string? Description { get; set; }
}
