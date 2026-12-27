using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Repositories;

public class OrdersRepositoryTests
{
    private const int ProductId = 1;

    private readonly DbContextOptions<MyShopContext> _options = TestDb.CreateOptions();

    public OrdersRepositoryTests()
    {
        using var db = new MyShopContext(_options);
        db.Users.Add(new User { Id = 1, Email = "a@b.com", Password = "x", FirstName = "F", LastName = "L" });
        db.Products.Add(new Product { Id = ProductId, ProductName = "Bread", Price = 10m, CategoryId = 1 });
        db.SaveChanges();
    }

    [Fact]
    public async Task AddOrder_SavesAndReturnsOrderWithItemsAndProducts()
    {
        var order = new Order { UserId = 1, Date = DateTime.Now, OrderSum = 20m };
        order.OrderItems.Add(new OrderItem { ProductId = ProductId, Quantity = 2 });

        var result = await CreateRepository().AddOrder(order);

        Assert.True(result.Id > 0);
        var item = Assert.Single(result.OrderItems);
        Assert.Equal(2, item.Quantity);
        Assert.NotNull(item.Product);
        Assert.Equal("Bread", item.Product.ProductName);
    }

    [Fact]
    public async Task GetOrderById_Exists_IncludesItemsAndProducts()
    {
        int orderId = await SeedOrderAsync();

        var result = await CreateRepository().GetOrderById(orderId);

        Assert.NotNull(result);
        var item = Assert.Single(result.OrderItems);
        Assert.Equal("Bread", item.Product.ProductName);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetOrderById_Unknown_ReturnsNull(int id)
    {
        await SeedOrderAsync();

        var result = await CreateRepository().GetOrderById(id);

        Assert.Null(result);
    }

    private OrdersRepository CreateRepository() => new(new MyShopContext(_options));

    private async Task<int> SeedOrderAsync()
    {
        using var db = new MyShopContext(_options);
        var order = new Order { UserId = 1, Date = DateTime.Now, OrderSum = 10m };
        order.OrderItems.Add(new OrderItem { ProductId = ProductId, Quantity = 1 });
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order.Id;
    }
}
