using ECommerce.Api.DTOs.Common;
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<Product?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<PagedResult<Product>> SearchAsync(
        ProductQueryDto query,
        CancellationToken cancellationToken);

    Task<bool> CategoryExistsAsync(
        int categoryId,
        CancellationToken cancellationToken);

    Task AddAsync(
        Product product,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Product product,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        Product product,
        CancellationToken cancellationToken);
}
