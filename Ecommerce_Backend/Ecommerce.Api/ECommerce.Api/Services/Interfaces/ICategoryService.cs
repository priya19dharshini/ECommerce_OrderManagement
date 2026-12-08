
using ECommerce.Api.DTOs.Category;

namespace ECommerce.Api.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<CategoryResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<int> GetCountAsync(CancellationToken cancellationToken);

    Task<CategoryResponseDto> CreateAsync(
        CategoryCreateDto dto,
        CancellationToken cancellationToken);

    Task<CategoryResponseDto?> UpdateAsync(
        int id,
        CategoryUpdateDto dto,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}
