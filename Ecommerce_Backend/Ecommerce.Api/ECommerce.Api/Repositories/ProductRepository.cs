
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Common;
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.ProductId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(
                p => p.ProductId == id,
                cancellationToken);
    }

    public async Task<PagedResult<Product>> SearchAsync(
        ProductQueryDto query,
        CancellationToken cancellationToken)
    {
        // Start with active products only.
        IQueryable<Product> products = _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive);

        // 1. Keyword search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string keyword = query.Search.Trim();

            products = products.Where(p =>
                p.ProductName.Contains(keyword));
        }

        // 2. Category filtering
        if (query.CategoryId.HasValue)
        {
            products = products.Where(p =>
                p.CategoryId == query.CategoryId.Value);
        }

        // 3. Minimum price filtering
        if (query.MinPrice.HasValue)
        {
            products = products.Where(p =>
                p.Price >= query.MinPrice.Value);
        }

        // 4. Maximum price filtering
        if (query.MaxPrice.HasValue)
        {
            products = products.Where(p =>
                p.Price <= query.MaxPrice.Value);
        }

        // Count before pagination.
        int totalCount = await products.CountAsync(
            cancellationToken);

        // 5. Sorting
        bool descending =
            query.SortOrder.Equals(
                "desc",
                StringComparison.OrdinalIgnoreCase);

        products = query.SortBy.ToLowerInvariant() switch
        {
            "price" => descending
                ? products.OrderByDescending(p => p.Price)
                : products.OrderBy(p => p.Price),

            "productname" => descending
                ? products.OrderByDescending(p => p.ProductName)
                : products.OrderBy(p => p.ProductName),

            _ => products.OrderBy(p => p.ProductName)
        };

        // 6. Pagination
        int page = Math.Max(1, query.Page);
        int pageSize = Math.Clamp(query.PageSize, 1, 100);

        List<Product> items = await products
            .Include(p => p.Category)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        // 7. Return paged result
        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<bool> CategoryExistsAsync(
        int categoryId,
        CancellationToken cancellationToken)
    {
        return await _context.Categories.AnyAsync(
            c => c.CategoryId == categoryId,
            cancellationToken);
    }


    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        // Add the new product.
        await _context.Products.AddAsync(
            product, cancellationToken);

        // Automatically create its inventory record.
        var inventory = new Inventory
        {
            Product = product,
            AvailableStock = 0,
            ReorderLevel = 10,
            LastUpdated = DateTime.UtcNow
        };

        await _context.Inventory.AddAsync(
            inventory, cancellationToken);

        // Save both records together.
        await _context.SaveChangesAsync(cancellationToken);
    }


    public async Task UpdateAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        _context.Products.Update(product);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        _context.Products.Remove(product);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
