using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services;

// ProductsServices, CategoriesServices and RatingBL only pass calls on to the repository.
// The tests check that nothing is lost on the way: every argument, the result, and exceptions.
public class PassThroughServicesTests
{
    [Fact]
    public async Task ProductsServices_GetProducts_PassesEveryArgumentAndReturnsResult()
    {
        var repository = new Mock<IProductsRepository>();
        var products = new List<Product> { new() { Id = 1 } };
        int?[] categoryIds = [1, 2];
        repository.Setup(r => r.GetProducts(2, 10, "red", 5, 50, categoryIds)).ReturnsAsync((products, 25));
        var service = new ProductsServices(repository.Object);

        var result = await service.GetProducts(2, 10, "red", 5, 50, categoryIds);

        Assert.Same(products, result.Products);
        Assert.Equal(25, result.TotalCount);
        repository.Verify(r => r.GetProducts(2, 10, "red", 5, 50, categoryIds), Times.Once);
    }

    [Fact]
    public async Task ProductsServices_GetProducts_NullFilters_ArePassedAsNull()
    {
        var repository = new Mock<IProductsRepository>();
        repository.Setup(r => r.GetProducts(It.IsAny<int>(), It.IsAny<int>(), null, null, null, It.IsAny<int?[]>()))
            .ReturnsAsync(([], 0));
        var service = new ProductsServices(repository.Object);

        var result = await service.GetProducts(1, 10, null, null, null, []);

        Assert.Empty(result.Products);
        repository.Verify(r => r.GetProducts(1, 10, null, null, null, It.IsAny<int?[]>()), Times.Once);
    }

    [Fact]
    public async Task ProductsServices_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        var repository = new Mock<IProductsRepository>();
        repository.Setup(r => r.GetProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ThrowsAsync(new InvalidOperationException());
        var service = new ProductsServices(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetProducts(1, 10, null, null, null, []));
    }

    [Fact]
    public async Task ProductsServices_GetProductById_PassesIdAndReturnsRepositoryResult()
    {
        var repository = new Mock<IProductsRepository>();
        var product = new Product { Id = 3 };
        repository.Setup(r => r.GetProductById(3)).ReturnsAsync(product);
        var service = new ProductsServices(repository.Object);

        var result = await service.GetProductById(3);

        Assert.Same(product, result);
    }

    [Fact]
    public async Task ProductsServices_GetProductById_Unknown_ReturnsNull()
    {
        var repository = new Mock<IProductsRepository>();
        repository.Setup(r => r.GetProductById(It.IsAny<int>())).ReturnsAsync((Product)null!);
        var service = new ProductsServices(repository.Object);

        var result = await service.GetProductById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CategoriesServices_GetCategories_ReturnsRepositoryResult()
    {
        var repository = new Mock<ICategoriesRepository>();
        var categories = new List<Category> { new() { Id = 1, CategoryName = "Food" } };
        repository.Setup(r => r.GetCategories()).ReturnsAsync(categories);
        var service = new CategoriesServices(repository.Object);

        var result = await service.GetCategories();

        Assert.Same(categories, result);
    }

    [Fact]
    public async Task CategoriesServices_NoCategories_ReturnsEmpty()
    {
        var repository = new Mock<ICategoriesRepository>();
        repository.Setup(r => r.GetCategories()).ReturnsAsync([]);
        var service = new CategoriesServices(repository.Object);

        var result = await service.GetCategories();

        Assert.Empty(result);
    }

    [Fact]
    public async Task CategoriesServices_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        var repository = new Mock<ICategoriesRepository>();
        repository.Setup(r => r.GetCategories()).ThrowsAsync(new InvalidOperationException());
        var service = new CategoriesServices(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetCategories());
    }

    [Fact]
    public async Task RatingBL_AddRating_PassesRatingToRepository()
    {
        var repository = new Mock<IRatingDL>();
        var rating = new Rating { Path = "/api/users" };
        var service = new RatingBL(repository.Object);

        await service.AddRating(rating);

        repository.Verify(r => r.AddRating(rating), Times.Once);
    }

    [Fact]
    public async Task RatingBL_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        var repository = new Mock<IRatingDL>();
        repository.Setup(r => r.AddRating(It.IsAny<Rating>())).ThrowsAsync(new InvalidOperationException());
        var service = new RatingBL(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddRating(new Rating()));
    }
}
