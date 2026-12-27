using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductsServices> _productsServices = new();
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController(_productsServices.Object, NullLogger<ProductsController>.Instance,
            TestMapper.Create());
    }

    [Fact]
    public async Task Get_ReturnsMappedProductsWithCategoryNameAndTotalCount()
    {
        var product = new Product
        {
            Id = 1,
            ProductName = "Ball",
            Price = 20m,
            Description = "red ball",
            ImageName = "1.png",
            Category = new Category { CategoryName = "Toys" },
        };
        _productsServices.Setup(service => service.GetProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync(([product], 25));

        var result = await _controller.Get(1, 10, null, null, null, []);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var page = Assert.IsType<ProductsPageDTOResponse>(ok.Value);
        var mapped = Assert.Single(page.Products);
        Assert.Equal(new ProductDTOResponse(1, "Ball", 20m, "red ball", "1.png", "Toys"), mapped);
        Assert.Equal(25, page.TotalCount);
    }

    [Fact]
    public async Task Get_PassesEveryQueryParameterToService()
    {
        int?[] categoryIds = [1, 2];
        _productsServices.Setup(service => service.GetProducts(2, 10, "red", 5, 50, categoryIds)).ReturnsAsync(([], 0));

        await _controller.Get(2, 10, "red", 5, 50, categoryIds);

        _productsServices.Verify(service => service.GetProducts(2, 10, "red", 5, 50, categoryIds), Times.Once);
    }

    [Fact]
    public async Task Get_NoProducts_Returns200WithEmptyListAndZeroCount()
    {
        _productsServices.Setup(service => service.GetProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync(([], 0));

        var result = await _controller.Get(1, 10, null, null, null, []);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var page = Assert.IsType<ProductsPageDTOResponse>(ok.Value);
        Assert.Empty(page.Products);
        Assert.Equal(0, page.TotalCount);
    }

    [Fact]
    public async Task Get_NoParameters_AsksForFirstPageOfTenWithNoFilters()
    {
        _productsServices.Setup(service => service.GetProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync(([], 0));

        await _controller.Get();

        _productsServices.Verify(service => service.GetProducts(1, 10, null, null, null,
            It.Is<int?[]>(categoryIds => categoryIds.Length == 0)), Times.Once);
    }

    // "?categoryIds=" arrives as [null]; it must mean "no category filter", not "a category that matches nothing".
    [Fact]
    public async Task Get_EmptyCategoryId_IsIgnored()
    {
        _productsServices.Setup(service => service.GetProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync(([], 0));

        await _controller.Get(categoryIds: [null]);

        _productsServices.Verify(service => service.GetProducts(1, 10, null, null, null,
            It.Is<int?[]>(categoryIds => categoryIds.Length == 0)), Times.Once);
    }

    [Fact]
    public async Task Get_EmptyCategoryIdAmongRealOnes_KeepsOnlyTheRealOnes()
    {
        _productsServices.Setup(service => service.GetProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync(([], 0));

        await _controller.Get(categoryIds: [null, 2]);

        _productsServices.Verify(service => service.GetProducts(1, 10, null, null, null,
            It.Is<int?[]>(categoryIds => categoryIds.SequenceEqual(new int?[] { 2 }))), Times.Once);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public async Task Get_PositionOrSkipBelowOne_Returns400AndDoesNotQuery(int position, int skip)
    {
        var result = await _controller.Get(position, skip);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        _productsServices.Verify(service => service.GetProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
            It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()), Times.Never);
    }

    [Fact]
    public async Task GetById_Exists_ReturnsMappedProductWithCategoryName()
    {
        var product = new Product
        {
            Id = 1,
            ProductName = "Ball",
            Price = 20m,
            Description = "red ball",
            ImageName = "1.png",
            Category = new Category { CategoryName = "Toys" },
        };
        _productsServices.Setup(service => service.GetProductById(1)).ReturnsAsync(product);

        var result = await _controller.Get(1);

        Assert.Equal(new ProductDTOResponse(1, "Ball", 20m, "red ball", "1.png", "Toys"), result.Value);
    }

    [Fact]
    public async Task GetById_Unknown_Returns404()
    {
        _productsServices.Setup(service => service.GetProductById(It.IsAny<int>())).ReturnsAsync((Product)null!);

        var result = await _controller.Get(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
