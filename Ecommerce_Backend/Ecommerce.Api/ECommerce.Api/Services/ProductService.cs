
using ECommerce.Api.DTOs.Common;
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(
            cancellationToken);

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(
            id, cancellationToken);

        return product == null ? null : MapToResponse(product);
    }

    public async Task<PagedResult<ProductResponseDto>> SearchAsync(
        ProductQueryDto query,
        CancellationToken cancellationToken)
    {
        var result = await _repository.SearchAsync(
            query, cancellationToken);

        return new PagedResult<ProductResponseDto>
        {
            Items = result.Items
                .Select(MapToResponse)
                .ToList(),

            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<ProductResponseDto> CreateAsync(
        ProductCreateDto dto,
        CancellationToken cancellationToken)
    {
        var productName = dto.ProductName.Trim();

        if (!await _repository.CategoryExistsAsync(
            dto.CategoryId, cancellationToken))
        {
            throw new InvalidOperationException(
                "The selected category does not exist.");
        }

        var product = new Product
        {
            ProductName = productName,
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            IsActive = true
        };

        await _repository.AddAsync(product, cancellationToken);

        var savedProduct = await _repository.GetByIdAsync(
            product.ProductId, cancellationToken);

        return MapToResponse(savedProduct ?? product);
    }

    public async Task<ProductResponseDto?> UpdateAsync(
        int id,
        ProductUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(
            id, cancellationToken);

        if (product == null)
            return null;

        if (!await _repository.CategoryExistsAsync(
            dto.CategoryId, cancellationToken))
        {
            throw new InvalidOperationException(
                "The selected category does not exist.");
        }

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        await _repository.UpdateAsync(product, cancellationToken);

        var updatedProduct = await _repository.GetByIdAsync(
            id, cancellationToken);

        return MapToResponse(updatedProduct ?? product);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(
            id, cancellationToken);

        if (product == null)
            return false;

        await _repository.DeleteAsync(product, cancellationToken);

        return true;
    }

    private static ProductResponseDto MapToResponse(Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.CategoryName,
            IsActive = product.IsActive
        };
    }
}
