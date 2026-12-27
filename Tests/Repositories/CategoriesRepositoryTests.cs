using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Repositories;

public class CategoriesRepositoryTests
{
    private readonly DbContextOptions<MyShopContext> _options = TestDb.CreateOptions();

    [Fact]
    public async Task GetCategories_EmptyTable_ReturnsEmpty()
    {
        var result = await CreateRepository().GetCategories();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCategories_ReturnsAllCategories()
    {
        using (var db = new MyShopContext(_options))
        {
            db.Categories.AddRange(
                new Category { CategoryName = "Food" },
                new Category { CategoryName = "Toys" });
            await db.SaveChangesAsync();
        }

        var result = await CreateRepository().GetCategories();

        Assert.Equal(["Food", "Toys"], result.Select(category => category.CategoryName).Order());
    }

    private CategoriesRepository CreateRepository() => new(new MyShopContext(_options));
}
