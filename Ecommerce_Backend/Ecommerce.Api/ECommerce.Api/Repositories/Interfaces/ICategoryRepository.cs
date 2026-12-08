
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(CancellationToken cancellationToken);

    Task<Category?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> CategoryNameExistsAsync(
        string categoryName,
        int? excludeCategoryId,
        CancellationToken cancellationToken);

    Task<bool> HasProductsAsync(
        int categoryId,
        CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);

    Task AddAsync(
        Category category,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Category category,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        Category category,
        CancellationToken cancellationToken);
}
