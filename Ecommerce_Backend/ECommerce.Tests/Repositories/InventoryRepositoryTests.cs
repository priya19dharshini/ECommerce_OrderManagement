
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests.Repositories;

public class InventoryRepositoryTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task SeedInventoryAsync(AppDbContext context)
    {
        context.Categories.Add(new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        });

        context.Products.AddRange(
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 50000,
                CategoryId = 1,
                IsActive = true
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Mouse",
                Price = 1000,
                CategoryId = 1,
                IsActive = true
            },
            new Product
            {
                ProductId = 3,
                ProductName = "Keyboard",
                Price = 2000,
                CategoryId = 1,
                IsActive = true
            }
        );

        context.Inventory.AddRange(
            new Inventory
            {
                InventoryId = 1,
                ProductId = 1,
                AvailableStock = 50,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow
            },
            new Inventory
            {
                InventoryId = 2,
                ProductId = 2,
                AvailableStock = 5,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow
            },
            new Inventory
            {
                InventoryId = 3,
                ProductId = 3,
                AvailableStock = 10,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow
            }
        );

        await context.SaveChangesAsync();
    }

    // TEST 1: Retrieve all inventory with product details
    [Fact]
    public async Task GetAllAsync_ShouldReturnInventoryWithProductDetails()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context);

        var repository = new InventoryRepository(context);

        var result = await repository.GetAllAsync(CancellationToken.None);

        Assert.Equal(3, result.Count);
        Assert.Equal("Keyboard", result[0].Product?.ProductName);
        Assert.Equal("Laptop", result[1].Product?.ProductName);
        Assert.Equal("Mouse", result[2].Product?.ProductName);
    }

    // TEST 2: Retrieve inventory by ProductId
    [Fact]
    public async Task GetByProductIdAsync_ShouldReturnMatchingInventory()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context);

        var repository = new InventoryRepository(context);

        var result = await repository.GetByProductIdAsync(
            1, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        Assert.Equal("Laptop", result.Product?.ProductName);
        Assert.Equal(50, result.AvailableStock);
    }

    // TEST 3: Return null when inventory does not exist
    [Fact]
    public async Task GetByProductIdAsync_ShouldReturnNull_WhenNotFound()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context);

        var repository = new InventoryRepository(context);

        var result = await repository.GetByProductIdAsync(
            999, CancellationToken.None);

        Assert.Null(result);
    }

    // TEST 4: Retrieve products at or below reorder level
    [Fact]
    public async Task GetLowStockAsync_ShouldReturnInventoryAtOrBelowReorderLevel()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context);

        var repository = new InventoryRepository(context);

        var result = await repository.GetLowStockAsync(CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, i => i.ProductId == 2);
        Assert.Contains(result, i => i.ProductId == 3);
        Assert.DoesNotContain(result, i => i.ProductId == 1);
    }

    // TEST 5: Save tracked inventory changes
    [Fact]
    public async Task SaveChangesAsync_ShouldPersistInventoryChanges()
    {
        using var context = CreateContext();

        await SeedInventoryAsync(context);

        var repository = new InventoryRepository(context);

        var inventory = await repository.GetByProductIdAsync(
            1, CancellationToken.None);

        Assert.NotNull(inventory);

        inventory.AvailableStock = 60;

        var result = await repository.SaveChangesAsync(
            CancellationToken.None);

        Assert.True(result);

        var updatedInventory = await context.Inventory
            .AsNoTracking()
            .FirstAsync(i => i.ProductId == 1);

        Assert.Equal(60, updatedInventory.AvailableStock);
    }
}
