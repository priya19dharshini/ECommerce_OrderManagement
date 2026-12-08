
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(
                c => c.CategoryId == id,
                cancellationToken);
    }

    public async Task<bool> CategoryNameExistsAsync(
        string categoryName,
        int? excludeCategoryId,
        CancellationToken cancellationToken)
    {
        return await _context.Categories.AnyAsync(
            c => c.CategoryName == categoryName &&
                 (!excludeCategoryId.HasValue ||
                  c.CategoryId != excludeCategoryId.Value),
            cancellationToken);
    }

    public async Task<bool> HasProductsAsync(
        int categoryId,
        CancellationToken cancellationToken)
    {
        return await _context.Products.AnyAsync(
            p => p.CategoryId == categoryId,
            cancellationToken);
    }

    public async Task<int> CountAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Categories.CountAsync(cancellationToken);
    }

    public async Task AddAsync(
        Category category,
        CancellationToken cancellationToken)
    {
        await _context.Categories.AddAsync(category, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Category category,
        CancellationToken cancellationToken)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Category category,
        CancellationToken cancellationToken)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
