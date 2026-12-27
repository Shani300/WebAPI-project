using System.Net.Http.Json;
using DTOs;
using Entities;

namespace WebApi.Tests.Integration;

public class CategoriesApiTests : IntegrationTestBase
{
    [Fact]
    public async Task Get_ReturnsAllCategories()
    {
        Seed(new Category { Id = 1, CategoryName = "Food" }, new Category { Id = 2, CategoryName = "Toys" });

        var categories = await Client.GetFromJsonAsync<List<CategoryDTO>>("/api/categories");

        Assert.Equal([new CategoryDTO(1, "Food"), new CategoryDTO(2, "Toys")], categories!.OrderBy(category => category.Id));
    }

    [Fact]
    public async Task Get_NoCategories_ReturnsEmptyJsonArray()
    {
        Assert.Equal("[]", await Client.GetStringAsync("/api/categories"));
    }
}
