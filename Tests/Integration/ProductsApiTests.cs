using System.Net;
using System.Net.Http.Json;
using DTOs;
using Entities;

namespace WebApi.Tests.Integration;

public class ProductsApiTests : IntegrationTestBase
{
    // Prices rise with the id, so the expected order is simply 1, 2, 3...
    private const int ProductCount = 12;

    public ProductsApiTests()
    {
        Seed(
            new Category { Id = 1, CategoryName = "Food" },
            new Category { Id = 2, CategoryName = "Toys" },
            new Category { Id = 3, CategoryName = "Books" });
        Seed(Enumerable.Range(1, ProductCount).Select(id => new Product
        {
            Id = id,
            ProductName = $"Product {id}",
            Price = id * 10,
            Description = id % 2 == 0 ? "red" : "blue",
            ImageName = $"{id}.jpg",
            CategoryId = (id - 1) % 3 + 1,
        }).ToArray<object>());
    }

    [Fact]
    public async Task Get_NoParameters_ReturnsFirstTenAndTotalCount()
    {
        var page = await GetPageAsync("");

        Assert.Equal(Enumerable.Range(1, 10), page.Products.Select(product => product.Id));
        Assert.Equal(ProductCount, page.TotalCount);
    }

    // Each case checks that the query string reaches the right parameter.
    [Theory]
    [InlineData("?position=2&skip=5", new[] { 6, 7, 8, 9, 10 }, ProductCount)]
    [InlineData("?position=2", new[] { 11, 12 }, ProductCount)]
    [InlineData("?position=99", new int[0], ProductCount)]
    [InlineData("?desc=red&skip=2", new[] { 2, 4 }, 6)]
    [InlineData("?minPrice=110", new[] { 11, 12 }, 2)]
    [InlineData("?maxPrice=20", new[] { 1, 2 }, 2)]
    [InlineData("?categoryIds=2", new[] { 2, 5, 8, 11 }, 4)]
    [InlineData("?categoryIds=1&categoryIds=2&maxPrice=50", new[] { 1, 2, 4, 5 }, 4)]
    [InlineData("?categoryIds=&maxPrice=20", new[] { 1, 2 }, 2)]
    [InlineData("?desc=red&minPrice=30&maxPrice=100&categoryIds=1&categoryIds=2", new[] { 4, 8, 10 }, 3)]
    public async Task Get_QueryString_ReturnsMatchingPage(string query, int[] expectedIds, int expectedTotalCount)
    {
        var page = await GetPageAsync(query);

        Assert.Equal(expectedIds, page.Products.Select(product => product.Id));
        Assert.Equal(expectedTotalCount, page.TotalCount);
    }

    [Theory]
    [InlineData("?position=0")]
    [InlineData("?skip=0")]
    [InlineData("?position=-1")]
    [InlineData("?position=abc")]
    [InlineData("?minPrice=cheap")]
    [InlineData("?categoryIds=food")]
    public async Task Get_InvalidQueryString_Returns400(string query)
    {
        var response = await Client.GetAsync("/api/products" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_Exists_ReturnsProductWithCategoryName()
    {
        var product = await Client.GetFromJsonAsync<ProductDTOResponse>("/api/products/2");

        Assert.Equal(new ProductDTOResponse(2, "Product 2", 20, "red", "2.jpg", "Toys"), product);
    }

    [Fact]
    public async Task GetById_Unknown_Returns404()
    {
        var response = await Client.GetAsync("/api/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<ProductsPageDTOResponse> GetPageAsync(string query)
    {
        var response = await Client.GetAsync("/api/products" + query);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await ReadAsync<ProductsPageDTOResponse>(response);
    }
}
