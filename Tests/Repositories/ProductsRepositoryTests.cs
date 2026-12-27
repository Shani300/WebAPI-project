using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Repositories;

public class ProductsRepositoryTests
{
    private const int FoodCategoryId = 1;
    private const int ToysCategoryId = 2;
    private const int UnknownCategoryId = 99;
    private const int AllProductsPageSize = 100;

    // Expected order of every product: by price, then by Id for equal prices.
    private static readonly int[] AllIdsSorted = [2, 1, 4, 3, 5];

    private readonly DbContextOptions<MyShopContext> _options = TestDb.CreateOptions();

    public ProductsRepositoryTests()
    {
        using var db = new MyShopContext(_options);
        db.Categories.AddRange(
            new Category { Id = FoodCategoryId, CategoryName = "Food" },
            new Category { Id = ToysCategoryId, CategoryName = "Toys" });
        db.Products.AddRange(
            CreateProduct(1, FoodCategoryId, 10m, "fresh bread"),
            CreateProduct(2, FoodCategoryId, 5m, "cold milk"),
            CreateProduct(3, ToysCategoryId, 20m, "red ball"),
            CreateProduct(4, ToysCategoryId, 10m, "red car"),
            CreateProduct(5, FoodCategoryId, 30m, "sweet cake"));
        db.SaveChanges();
    }

    [Fact]
    public async Task GetProducts_NoFilters_ReturnsAllSortedByPriceThenId()
    {
        var result = await GetProductIdsAsync();

        Assert.Equal(AllIdsSorted, result);
    }

    [Theory]
    [InlineData(1, new[] { 2, 1 })]
    [InlineData(2, new[] { 4, 3 })]
    [InlineData(3, new[] { 5 })]
    [InlineData(4, new int[0])]
    public async Task GetProducts_Paging_ReturnsRequestedPage(int position, int[] expectedIds)
    {
        var result = await GetProductIdsAsync(position: position, pageSize: 2);

        Assert.Equal(expectedIds, result);
    }

    // The total counts every match, not only the products on the requested page.
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task GetProducts_Paging_TotalCountIsTheSameOnEveryPage(int position)
    {
        var (_, totalCount) = await CreateRepository().GetProducts(position, 2, null, null, null, []);

        Assert.Equal(AllIdsSorted.Length, totalCount);
    }

    [Fact]
    public async Task GetProducts_Filters_TotalCountCountsOnlyMatches()
    {
        var (products, totalCount) = await CreateRepository().GetProducts(1, 1, "red", null, null, [ToysCategoryId]);

        Assert.Single(products);
        Assert.Equal(2, totalCount);
    }

    [Fact]
    public async Task GetProducts_NothingFound_TotalCountIsZero()
    {
        var (_, totalCount) = await CreateRepository().GetProducts(1, AllProductsPageSize, "no such product", null, null, []);

        Assert.Equal(0, totalCount);
    }

    [Fact]
    public async Task GetProducts_DescriptionFilter_MatchesPartOfDescription()
    {
        var result = await GetProductIdsAsync(desc: "red");

        Assert.Equal([4, 3], result);
    }

    [Fact]
    public async Task GetProducts_EmptyDescription_ReturnsAll()
    {
        var result = await GetProductIdsAsync(desc: "");

        Assert.Equal(AllIdsSorted, result);
    }

    [Fact]
    public async Task GetProducts_DescriptionNotFound_ReturnsEmpty()
    {
        var result = await GetProductIdsAsync(desc: "no such product");

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetProducts_MinPriceOnly_IncludesBoundary()
    {
        var result = await GetProductIdsAsync(minPrice: 10);

        Assert.Equal([1, 4, 3, 5], result);
    }

    [Fact]
    public async Task GetProducts_MaxPriceOnly_IncludesBoundary()
    {
        var result = await GetProductIdsAsync(maxPrice: 10);

        Assert.Equal([2, 1, 4], result);
    }

    [Fact]
    public async Task GetProducts_MinAndMaxPrice_BothBoundariesIncluded()
    {
        var result = await GetProductIdsAsync(minPrice: 10, maxPrice: 20);

        Assert.Equal([1, 4, 3], result);
    }

    [Fact]
    public async Task GetProducts_MinPriceAboveMaxPrice_ReturnsEmpty()
    {
        var result = await GetProductIdsAsync(minPrice: 20, maxPrice: 10);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetProducts_OneCategory_ReturnsOnlyThatCategory()
    {
        var result = await GetProductIdsAsync(categoryIds: [FoodCategoryId]);

        Assert.Equal([2, 1, 5], result);
    }

    [Fact]
    public async Task GetProducts_SeveralCategories_ReturnsAllOfThem()
    {
        var result = await GetProductIdsAsync(categoryIds: [FoodCategoryId, ToysCategoryId]);

        Assert.Equal(AllIdsSorted, result);
    }

    [Fact]
    public async Task GetProducts_UnknownCategory_ReturnsEmpty()
    {
        var result = await GetProductIdsAsync(categoryIds: [UnknownCategoryId]);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetProducts_AllFiltersTogether()
    {
        var result = await GetProductIdsAsync(desc: "red", minPrice: 15, maxPrice: 25, categoryIds: [ToysCategoryId]);

        Assert.Equal([3], result);
    }

    [Fact]
    public async Task GetProducts_LoadsCategory()
    {
        var (products, _) = await CreateRepository().GetProducts(1, AllProductsPageSize, null, null, null, []);

        Assert.All(products, product => Assert.NotNull(product.Category));
        Assert.Equal("Food", products.First(product => product.Id == 2).Category.CategoryName);
    }

    // Known problem: position 0 gives Skip(-pageSize). The in-memory provider treats it as Skip(0)
    // and returns the first page, but SQL Server rejects a negative OFFSET and throws.
    // position and skip are 0 when the query string leaves them out.
    [Fact]
    public async Task GetProducts_PositionZero_InMemoryReturnsFirstPage()
    {
        var result = await GetProductIdsAsync(position: 0, pageSize: 2);

        Assert.Equal([2, 1], result);
    }

    // Known problem: a page size of 0 always returns an empty list.
    [Fact]
    public async Task GetProducts_PageSizeZero_ReturnsEmpty()
    {
        var result = await GetProductIdsAsync(pageSize: 0);

        Assert.Empty(result);
    }

    // Known problem: categoryIds is not checked for null (categoryIds.Length).
    // The controller always passes an array, but any other caller crashes.
    [Fact]
    public async Task GetProducts_NullCategoryIds_Throws()
    {
        await Assert.ThrowsAnyAsync<Exception>(
            () => CreateRepository().GetProducts(1, AllProductsPageSize, null, null, null, null!));
    }

    // The category is needed for CategoryName in the response.
    [Fact]
    public async Task GetProductById_Exists_ReturnsProductWithCategory()
    {
        var result = await CreateRepository().GetProductById(3);

        Assert.NotNull(result);
        Assert.Equal("red ball", result.Description);
        Assert.Equal("Toys", result.Category.CategoryName);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetProductById_Unknown_ReturnsNull(int id)
    {
        var result = await CreateRepository().GetProductById(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetProductsByIds_AllExist_ReturnsAll()
    {
        var result = await CreateRepository().GetProductsByIds([1, 3]);

        Assert.Equal([1, 3], result.Select(product => product.Id).Order());
    }

    [Fact]
    public async Task GetProductsByIds_SomeUnknown_ReturnsOnlyExisting()
    {
        var result = await CreateRepository().GetProductsByIds([1, 404]);

        Assert.Equal([1], result.Select(product => product.Id));
    }

    [Fact]
    public async Task GetProductsByIds_EmptyList_ReturnsEmpty()
    {
        var result = await CreateRepository().GetProductsByIds([]);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetProductsByIds_DuplicateIds_ReturnsEachProductOnce()
    {
        var result = await CreateRepository().GetProductsByIds([1, 1, 1]);

        Assert.Single(result);
    }

    private ProductsRepository CreateRepository() => new(new MyShopContext(_options));

    private async Task<List<int>> GetProductIdsAsync(int position = 1, int pageSize = AllProductsPageSize,
        string? desc = null, int? minPrice = null, int? maxPrice = null, int?[]? categoryIds = null)
    {
        var (products, _) = await CreateRepository().GetProducts(position, pageSize, desc, minPrice, maxPrice, categoryIds ?? []);
        return products.Select(product => product.Id).ToList();
    }

    private static Product CreateProduct(int id, int categoryId, decimal price, string description) => new()
    {
        Id = id,
        ProductName = $"Product {id}",
        CategoryId = categoryId,
        Price = price,
        Description = description,
        ImageName = $"{id}.png",
    };
}
