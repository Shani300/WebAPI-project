using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Controllers;

public class CategoriesControllerTests
{
    private readonly Mock<ICategoriesServices> _categoriesServices = new();
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _controller = new CategoriesController(_categoriesServices.Object, TestMapper.Create());
    }

    [Fact]
    public async Task Get_ReturnsMappedCategories()
    {
        _categoriesServices.Setup(service => service.GetCategories()).ReturnsAsync(
        [
            new Category { Id = 1, CategoryName = "Food" },
            new Category { Id = 2, CategoryName = "Toys" },
        ]);

        var result = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var categories = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
        Assert.Equal([new CategoryDTO(1, "Food"), new CategoryDTO(2, "Toys")], categories);
    }

    [Fact]
    public async Task Get_NoCategories_Returns200WithEmptyList()
    {
        _categoriesServices.Setup(service => service.GetCategories()).ReturnsAsync([]);

        var result = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
    }

    // The controller does not catch errors: ErrorHandlingMiddleware turns them into a logged 500.
    [Fact]
    public async Task Get_ServiceThrows_ExceptionReachesTheMiddleware()
    {
        _categoriesServices.Setup(service => service.GetCategories()).ThrowsAsync(new InvalidOperationException());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.Get());
    }
}
