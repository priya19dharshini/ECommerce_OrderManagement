
using ECommerce.Api.DTOs.Category;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var categories = await _repository.GetAllAsync(cancellationToken);

        return categories.Select(MapToResponse).ToList();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdAsync(
            id, cancellationToken);

        return category == null ? null : MapToResponse(category);
    }

    public Task<int> GetCountAsync(CancellationToken cancellationToken)
    {
        return _repository.CountAsync(cancellationToken);
    }

    public async Task<CategoryResponseDto> CreateAsync(
        CategoryCreateDto dto,
        CancellationToken cancellationToken)
    {
        var categoryName = dto.CategoryName.Trim();

        if (await _repository.CategoryNameExistsAsync(
            categoryName, null, cancellationToken))
        {
            throw new InvalidOperationException(
                "A category with this name already exists.");
        }

        var category = new Category
        {
            CategoryName = categoryName,
            Description = dto.Description?.Trim(),
            IsActive = true
        };

        await _repository.AddAsync(category, cancellationToken);

        return MapToResponse(category);
    }

    public async Task<CategoryResponseDto?> UpdateAsync(
        int id,
        CategoryUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdAsync(
            id, cancellationToken);

        if (category == null)
            return null;

        var categoryName = dto.CategoryName.Trim();

        if (await _repository.CategoryNameExistsAsync(
            categoryName, id, cancellationToken))
        {
            throw new InvalidOperationException(
                "A category with this name already exists.");
        }

        category.CategoryName = categoryName;
        category.Description = dto.Description?.Trim();
        category.IsActive = dto.IsActive;

        await _repository.UpdateAsync(category, cancellationToken);

        return MapToResponse(category);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdAsync(
            id, cancellationToken);

        if (category == null)
            return false;

        if (await _repository.HasProductsAsync(id, cancellationToken))
        {
            throw new InvalidOperationException(
                "Cannot delete a category that has products.");
        }

        await _repository.DeleteAsync(category, cancellationToken);

        return true;
    }

    private static CategoryResponseDto MapToResponse(Category category)
    {
        return new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}
