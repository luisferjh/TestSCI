using Microsoft.AspNetCore.Mvc;
using Moq;
using TestSCIProductAPI.Controllers;
using TestSCIProductAPI.Models;
using TestSCIProductAPI.Repositories;
using TestSCIProductAPI.Services;
using Xunit;

namespace TestSCIProductAPI.Tests;

public class ProductsControllerTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly Mock<IExchangeRateService> _mockExchangeService;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _mockExchangeService = new Mock<IExchangeRateService>();
        _controller = new ProductsController(_mockRepo.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithListOfProducts()
    {
        // Arrange
        var mockProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Product 1", Price = 10.0m },
            new Product { Id = 2, Name = "Product 2", Price = 20.0m }
        };
        _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(mockProducts);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnProducts = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
        Assert.Equal(2, returnProducts.Count());
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.GetByIdAsync(99)).ReturnsAsync((Product)null!);

        // Act
        var result = await _controller.GetById(99);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WhenProductExists()
    {
        // Arrange
        var mockProduct = new Product { Id = 1, Name = "Product 1" };
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(mockProduct);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnProduct = Assert.IsType<Product>(okResult.Value);
        Assert.Equal(1, returnProduct.Id);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenModelStateIsInvalid()
    {
        // Arrange
        _controller.ModelState.AddModelError("Name", "Required");
        var product = new Product(); // Missing required fields

        // Act
        var result = await _controller.Create(product);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WhenProductIsValid()
    {
        // Arrange
        var newProduct = new Product { Name = "New Product", Price = 100 };
        _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Product>())).ReturnsAsync(1);

        // Act
        var result = await _controller.Create(newProduct);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal("GetById", createdAtActionResult.ActionName);
        Assert.Equal(1, createdAtActionResult.RouteValues?["id"]);
        
        var returnedProduct = Assert.IsType<Product>(createdAtActionResult.Value);
        Assert.Equal(1, returnedProduct.Id);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenIdMismatch()
    {
        // Arrange
        var productToUpdate = new Product { Id = 2, Name = "Updated" };

        // Act
        var result = await _controller.Update(1, productToUpdate);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var productToUpdate = new Product { Id = 1, Name = "Updated" };
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Product)null!);

        // Act
        var result = await _controller.Update(1, productToUpdate);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenUpdateIsSuccessful()
    {
        // Arrange
        var existingProduct = new Product { Id = 1, Name = "Original" };
        var productToUpdate = new Product { Id = 1, Name = "Updated" };
        
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(existingProduct);
        _mockRepo.Setup(repo => repo.UpdateAsync(productToUpdate)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(1, productToUpdate);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockRepo.Verify(repo => repo.UpdateAsync(productToUpdate), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.GetByIdAsync(99)).ReturnsAsync((Product)null!);

        // Act
        var result = await _controller.Delete(99);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenDeleteIsSuccessful()
    {
        // Arrange
        var existingProduct = new Product { Id = 1, Name = "Product 1" };
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(existingProduct);
        _mockRepo.Setup(repo => repo.DeleteAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockRepo.Verify(repo => repo.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetProductPriceInCurrency_ReturnsOk_WithConvertedPrice()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Test", Price = 100m };
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);
        _mockExchangeService.Setup(s => s.GetExchangeRateAsync("USD", "EUR")).ReturnsAsync(0.9m);

        // Act
        var result = await _controller.GetProductPriceInCurrency(1, "EUR", _mockExchangeService.Object);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        
        // We use dynamic/reflection here because the controller returns an anonymous object
        var resultValue = okResult.Value;
        Assert.NotNull(resultValue);
        
        var convertedPriceProperty = resultValue.GetType().GetProperty("ConvertedPrice");
        Assert.NotNull(convertedPriceProperty);
        
        var convertedPriceValue = (decimal)convertedPriceProperty.GetValue(resultValue)!;
        Assert.Equal(90.0m, convertedPriceValue);
    }
}