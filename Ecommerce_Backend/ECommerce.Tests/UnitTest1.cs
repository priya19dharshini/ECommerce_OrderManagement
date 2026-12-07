
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests
{
    public class AppDbContextTests
    {
        [Fact]
        public async Task AddCategory_ShouldSaveCategorySuccessfully()
        {
            // Arrange: Create an InMemory database
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            var category = new Category
            {
                CategoryName = "Electronics",
                Description = "Electronic gadgets",
                IsActive = true
            };

            // Act: Save the category
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            // Assert: Verify the category was saved
            var savedCategory = await context.Categories
                .FirstOrDefaultAsync(c => c.CategoryName == "Electronics");

            Assert.NotNull(savedCategory);
            Assert.Equal("Electronics", savedCategory.CategoryName);
            Assert.Equal(1, await context.Categories.CountAsync());
        }
    }
}
