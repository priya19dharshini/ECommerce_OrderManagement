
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
                .Setup(repo => repo.GetByIdAsync(
                    1, CancellationToken.None))
                .ReturnsAsync(category);

            var categoryService =
                new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.GetByIdAsync(
                1, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.CategoryId);
            Assert.Equal("Electronics", result.CategoryName);
            Assert.Equal("Electronic gadgets", result.Description);
            Assert.True(result.IsActive);

            mockRepository.Verify(
                repo => repo.GetByIdAsync(
                    1, CancellationToken.None),
                Times.Once);
        }


        [Fact]
        public async Task CreateAsync_ShouldCreateCategory_WhenNameIsUnique()
        {
            // Arrange
            var dto = new ECommerce.Api.DTOs.Category.CategoryCreateDto
            {
                CategoryName = "Electronics",
                Description = "Electronic gadgets"
            };

            var mockRepository = new Mock<ICategoryRepository>();

            mockRepository
                .Setup(repo => repo.CategoryNameExistsAsync(
                    "Electronics", null, CancellationToken.None))
                .ReturnsAsync(false);

            mockRepository
                .Setup(repo => repo.AddAsync(
                    It.IsAny<Category>(), CancellationToken.None))
                .Returns(Task.CompletedTask);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.CreateAsync(
                dto, CancellationToken.None);

            // Assert
            Assert.Equal("Electronics", result.CategoryName);
            Assert.Equal("Electronic gadgets", result.Description);
            Assert.True(result.IsActive);

            mockRepository.Verify(
                repo => repo.AddAsync(
                    It.Is<Category>(c =>
                        c.CategoryName == "Electronics" &&
                        c.IsActive),
                    CancellationToken.None),
                Times.Once);
        }


        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenCategoryNameAlreadyExists()
        {
            // Arrange
            var dto = new ECommerce.Api.DTOs.Category.CategoryCreateDto
            {
                CategoryName = "Electronics",
                Description = "Electronic gadgets"
            };

            var mockRepository = new Mock<ICategoryRepository>();

            mockRepository
                .Setup(repo => repo.CategoryNameExistsAsync(
                    "Electronics", null, CancellationToken.None))
                .ReturnsAsync(true);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => categoryService.CreateAsync(dto, CancellationToken.None));

            Assert.Equal(
                "A category with this name already exists.",
                exception.Message);

            mockRepository.Verify(
                repo => repo.AddAsync(
                    It.IsAny<Category>(), CancellationToken.None),
                Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateCategory_WhenCategoryExists()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics",
                Description = "Old description",
                IsActive = true
            };

            var dto = new ECommerce.Api.DTOs.Category.CategoryUpdateDto
            {
                CategoryName = "Mobile Phones",
                Description = "Smartphones and accessories",
                IsActive = true
            };

            var mockRepository = new Mock<ICategoryRepository>();

            mockRepository
                .Setup(repo => repo.GetByIdAsync(
                    1, CancellationToken.None))
                .ReturnsAsync(category);

            mockRepository
                .Setup(repo => repo.CategoryNameExistsAsync(
                    "Mobile Phones", 1, CancellationToken.None))
                .ReturnsAsync(false);

            mockRepository
                .Setup(repo => repo.UpdateAsync(
                    category, CancellationToken.None))
                .Returns(Task.CompletedTask);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.UpdateAsync(
                1, dto, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Mobile Phones", result.CategoryName);
            Assert.Equal("Smartphones and accessories", result.Description);
            Assert.True(result.IsActive);

            mockRepository.Verify(
                repo => repo.UpdateAsync(category, CancellationToken.None),
                Times.Once);
        }


        [Fact]
        public async Task DeleteAsync_ShouldDeleteCategory_WhenCategoryExistsAndHasNoProducts()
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
                .Setup(repo => repo.GetByIdAsync(
                    1, CancellationToken.None))
                .ReturnsAsync(category);

            mockRepository
                .Setup(repo => repo.HasProductsAsync(
                    1, CancellationToken.None))
                .ReturnsAsync(false);

            mockRepository
                .Setup(repo => repo.DeleteAsync(
                    category, CancellationToken.None))
                .Returns(Task.CompletedTask);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.DeleteAsync(
                1, CancellationToken.None);

            // Assert
            Assert.True(result);

            mockRepository.Verify(
                repo => repo.DeleteAsync(category, CancellationToken.None),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenCategoryHasProducts()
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
                .Setup(repo => repo.GetByIdAsync(
                    1, CancellationToken.None))
                .ReturnsAsync(category);

            mockRepository
                .Setup(repo => repo.HasProductsAsync(
                    1, CancellationToken.None))
                .ReturnsAsync(true);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => categoryService.DeleteAsync(1, CancellationToken.None));

            Assert.Equal(
                "Cannot delete a category that has products.",
                exception.Message);

            mockRepository.Verify(
                repo => repo.DeleteAsync(
                    It.IsAny<Category>(), CancellationToken.None),
                Times.Never);
        }


        [Fact]
        public async Task GetAllAsync_ShouldReturnAllCategories()
        {
            // Arrange
            var categories = new List<Category>
    {
        new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Electronic gadgets",
            IsActive = true
        },
        new Category
        {
            CategoryId = 2,
            CategoryName = "Clothing",
            Description = "Fashion products",
            IsActive = true
        }
    };

            var mockRepository = new Mock<ICategoryRepository>();

            mockRepository
                .Setup(repo => repo.GetAllAsync(CancellationToken.None))
                .ReturnsAsync(categories);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.GetAllAsync(CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Electronics", result[0].CategoryName);
            Assert.Equal("Clothing", result[1].CategoryName);

            mockRepository.Verify(
                repo => repo.GetAllAsync(CancellationToken.None),
                Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenCategoryDoesNotExist()
        {
            // Arrange
            var mockRepository = new Mock<ICategoryRepository>();

            mockRepository
                .Setup(repo => repo.GetByIdAsync(
                    99, CancellationToken.None))
                .ReturnsAsync((Category?)null);

            var categoryService = new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.GetByIdAsync(
                99, CancellationToken.None);

            // Assert
            Assert.Null(result);

            mockRepository.Verify(
                repo => repo.GetByIdAsync(99, CancellationToken.None),
                Times.Once);
        }


    }
}
