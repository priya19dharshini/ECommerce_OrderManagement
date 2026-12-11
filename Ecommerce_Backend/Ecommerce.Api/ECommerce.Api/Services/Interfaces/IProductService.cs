using ECommerce.Api.DTOs.Common;
using ECommerce.Api.DTOs.Product;

namespace ECommerce.Api.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<ProductResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<PagedResult<ProductResponseDto>> SearchAsync(
        ProductQueryDto query,
        CancellationToken cancellationToken);

    Task<ProductResponseDto> CreateAsync(
        ProductCreateDto dto,
        CancellationToken cancellationToken);

    Task<ProductResponseDto?> UpdateAsync(
        int id,
        ProductUpdateDto dto,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}