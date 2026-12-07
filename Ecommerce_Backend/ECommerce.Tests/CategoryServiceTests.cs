
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetByIdAsync_ShouldReturnCategory_WhenCategoryExists()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics",
                Description = "Electronic gadgets",
                IsActive = true
            };

            var mockRepository = new Mock<ICategoryRepository>();

            mockRepository
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(category);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.CategoryId);
            Assert.Equal("Electronics", result.CategoryName);

            mockRepository.Verify(
                repo => repo.GetByIdAsync(1),
                Times.Once);
        }
    }
}
