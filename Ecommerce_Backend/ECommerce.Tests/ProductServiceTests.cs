
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using ECommerce.Api.DTOs.Common;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Description = "Business laptop",
            Price = 55000,
            CategoryId = 1,
            IsActive = true,
            Category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            }
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                1, CancellationToken.None))
            .ReturnsAsync(product);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.GetByIdAsync(
            1, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal(55000, result.Price);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.True(result.IsActive);

        mockRepository.Verify(
            repo => repo.GetByIdAsync(1, CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct_WhenCategoryExists()
    {
        // Arrange
        var dto = new ProductCreateDto
        {
            ProductName = "Laptop",
            Description = "Business laptop",
            Price = 55000,
            CategoryId = 1
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.CategoryExistsAsync(
                1, CancellationToken.None))
            .ReturnsAsync(true);

        mockRepository
            .Setup(repo => repo.AddAsync(
                It.IsAny<Product>(), CancellationToken.None))
            .Callback<Product, CancellationToken>((product, _) =>
            {
                product.ProductId = 1;
            })
            .Returns(Task.CompletedTask);

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                1, CancellationToken.None))
            .ReturnsAsync(new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Description = "Business laptop",
                Price = 55000,
                CategoryId = 1,
                IsActive = true,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            });

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.CreateAsync(
            dto, CancellationToken.None);

        // Assert
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal("Business laptop", result.Description);
        Assert.Equal(55000, result.Price);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.True(result.IsActive);

        mockRepository.Verify(
            repo => repo.AddAsync(
                It.Is<Product>(p =>
                    p.ProductName == "Laptop" &&
                    p.CategoryId == 1 &&
                    p.IsActive),
                CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenCategoryDoesNotExist()
    {
        // Arrange
        var dto = new ProductCreateDto
        {
            ProductName = "Laptop",
            Description = "Business laptop",
            Price = 55000,
            CategoryId = 99
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.CategoryExistsAsync(
                99, CancellationToken.None))
            .ReturnsAsync(false);

        var productService = new ProductService(mockRepository.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => productService.CreateAsync(dto, CancellationToken.None));

        Assert.Equal(
            "The selected category does not exist.",
            exception.Message);

        mockRepository.Verify(
            repo => repo.AddAsync(
                It.IsAny<Product>(), CancellationToken.None),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Description = "Old description",
            Price = 50000,
            CategoryId = 1,
            IsActive = true
        };

        var dto = new ProductUpdateDto
        {
            ProductName = "Gaming Laptop",
            Description = "Gaming laptop",
            Price = 75000,
            CategoryId = 1,
            IsActive = true
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                1, CancellationToken.None))
            .ReturnsAsync(product);

        mockRepository
            .Setup(repo => repo.CategoryExistsAsync(
                1, CancellationToken.None))
            .ReturnsAsync(true);

        mockRepository
            .Setup(repo => repo.UpdateAsync(
                product, CancellationToken.None))
            .Returns(Task.CompletedTask);

        var updatedProduct = new Product
        {
            ProductId = 1,
            ProductName = "Gaming Laptop",
            Description = "Gaming laptop",
            Price = 75000,
            CategoryId = 1,
            IsActive = true,
            Category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            }
        };

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                1, CancellationToken.None))
            .ReturnsAsync(() => product.ProductName == "Gaming Laptop"
                ? updatedProduct
                : product);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.UpdateAsync(
            1, dto, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Gaming Laptop", result.ProductName);
        Assert.Equal(75000, result.Price);
        Assert.Equal("Electronics", result.CategoryName);

        mockRepository.Verify(
            repo => repo.UpdateAsync(product, CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        var dto = new ProductUpdateDto
        {
            ProductName = "Gaming Laptop",
            Description = "Gaming laptop",
            Price = 75000,
            CategoryId = 1,
            IsActive = true
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                99, CancellationToken.None))
            .ReturnsAsync((Product?)null);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.UpdateAsync(
            99, dto, CancellationToken.None);

        // Assert
        Assert.Null(result);

        mockRepository.Verify(
            repo => repo.UpdateAsync(
                It.IsAny<Product>(), CancellationToken.None),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 55000,
            CategoryId = 1,
            IsActive = true
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                1, CancellationToken.None))
            .ReturnsAsync(product);

        mockRepository
            .Setup(repo => repo.DeleteAsync(
                product, CancellationToken.None))
            .Returns(Task.CompletedTask);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.DeleteAsync(
            1, CancellationToken.None);

        // Assert
        Assert.True(result);

        mockRepository.Verify(
            repo => repo.DeleteAsync(product, CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                99, CancellationToken.None))
            .ReturnsAsync((Product?)null);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.DeleteAsync(
            99, CancellationToken.None);

        // Assert
        Assert.False(result);

        mockRepository.Verify(
            repo => repo.DeleteAsync(
                It.IsAny<Product>(), CancellationToken.None),
            Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                CategoryId = 1,
                IsActive = true,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            },
            new Product
            {
                ProductId = 2,
                ProductName = "T-Shirt",
                Price = 500,
                CategoryId = 2,
                IsActive = true,
                Category = new Category
                {
                    CategoryId = 2,
                    CategoryName = "Clothing"
                }
            }
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.GetAllAsync(CancellationToken.None))
            .ReturnsAsync(products);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.GetAllAsync(
            CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Laptop", result[0].ProductName);
        Assert.Equal("T-Shirt", result[1].ProductName);
        Assert.Equal("Electronics", result[0].CategoryName);
        Assert.Equal("Clothing", result[1].CategoryName);

        mockRepository.Verify(
            repo => repo.GetAllAsync(CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(
                99, CancellationToken.None))
            .ReturnsAsync((Product?)null);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.GetByIdAsync(
            99, CancellationToken.None);

        // Assert
        Assert.Null(result);

        mockRepository.Verify(
            repo => repo.GetByIdAsync(99, CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnMatchingProducts()
    {
        // Arrange
        var query = new ProductQueryDto
        {
            Search = "Laptop",
            Page = 1,
            PageSize = 10
        };

        var pagedProducts = new PagedResult<Product>
        {
            Items = new List<Product>
        {
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                CategoryId = 1,
                IsActive = true,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            }
        },
            TotalCount = 1,
            Page = 1,
            PageSize = 10
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.SearchAsync(
                query, CancellationToken.None))
            .ReturnsAsync(pagedProducts);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.SearchAsync(
            query, CancellationToken.None);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(55000, result.Items[0].Price);
        Assert.Equal("Electronics", result.Items[0].CategoryName);

        mockRepository.Verify(
            repo => repo.SearchAsync(query, CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnPaginationInformation()
    {
        // Arrange
        var query = new ProductQueryDto
        {
            Page = 2,
            PageSize = 5
        };

        var pagedProducts = new PagedResult<Product>
        {
            Items = new List<Product>
        {
            new Product
            {
                ProductId = 6,
                ProductName = "Keyboard",
                Price = 1500,
                CategoryId = 1,
                IsActive = true
            }
        },
            TotalCount = 11,
            Page = 2,
            PageSize = 5
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.SearchAsync(
                query, CancellationToken.None))
            .ReturnsAsync(pagedProducts);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.SearchAsync(
            query, CancellationToken.None);

        // Assert
        Assert.Equal(11, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnEmptyItems_WhenNoProductsMatch()
    {
        // Arrange
        var query = new ProductQueryDto
        {
            Search = "NonExistingProduct",
            Page = 1,
            PageSize = 10
        };

        var pagedProducts = new PagedResult<Product>
        {
            Items = new List<Product>(),
            TotalCount = 0,
            Page = 1,
            PageSize = 10
        };

        var mockRepository = new Mock<IProductRepository>();

        mockRepository
            .Setup(repo => repo.SearchAsync(
                query, CancellationToken.None))
            .ReturnsAsync(pagedProducts);

        var productService = new ProductService(mockRepository.Object);

        // Act
        var result = await productService.SearchAsync(
            query, CancellationToken.None);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
    }

}
