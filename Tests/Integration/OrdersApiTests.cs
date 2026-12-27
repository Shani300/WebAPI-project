using System.Net;
using System.Net.Http.Json;
using DTOs;
using Entities;

namespace WebApi.Tests.Integration;

public class OrdersApiTests : IntegrationTestBase
{
    private const int UserId = 1;
    private const int BreadId = 3;
    private const int MilkId = 4;

    public OrdersApiTests()
    {
        Seed(
            new User { Id = UserId, Email = "a@b.com", Password = "x", FirstName = "F", LastName = "L" },
            new Category { Id = 1, CategoryName = "Food" },
            new Product { Id = BreadId, ProductName = "Bread", Price = 10.5m, CategoryId = 1 },
            new Product { Id = MilkId, ProductName = "Milk", Price = 6m, CategoryId = 1 });
    }

    [Fact]
    public async Task Post_ValidOrder_Returns201WithSumAndProductDetails()
    {
        var request = new OrderDTORequest(UserId, [new(BreadId, 2), new(MilkId, 1)]);

        var response = await Client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await ReadAsync<OrderDTOResponse>(response);
        Assert.Equal(27m, order.OrderSum);
        Assert.Equal(UserId, order.UserId);
        Assert.Equal(2, order.OrderItems.Count);
        var bread = Assert.Single(order.OrderItems, item => item.ProductId == BreadId);
        Assert.Equal("Bread", bread.ProductName);
        Assert.Equal(10.5m, bread.Price);
        Assert.Equal(2, bread.Quantity);
    }

    [Fact]
    public async Task Post_ValidOrder_LocationLeadsToTheSavedOrder()
    {
        var response = await Client.PostAsJsonAsync("/api/orders", new OrderDTORequest(UserId, [new(BreadId, 2)]));

        var created = await ReadAsync<OrderDTOResponse>(response);
        Assert.NotNull(response.Headers.Location);
        var fetched = await Client.GetFromJsonAsync<OrderDTOResponse>(response.Headers.Location);
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);
        Assert.Equal(21m, fetched.OrderSum);
        Assert.Equal("Bread", Assert.Single(fetched.OrderItems).ProductName);
    }

    [Fact]
    public async Task Post_SumAndDateInBody_AreIgnored()
    {
        var before = DateTime.Now;

        var response = await Client.PostAsync("/api/orders", Json(
            """{"userId":1,"orderSum":0.01,"date":"2000-01-01","orderItems":[{"productId":3,"quantity":1}]}"""));

        var order = await ReadAsync<OrderDTOResponse>(response);
        Assert.Equal(10.5m, order.OrderSum);
        Assert.InRange(order.Date, before, DateTime.Now);
    }

    [Theory]
    [InlineData("""{"userId":1}""")]
    [InlineData("""{"userId":1,"orderItems":null}""")]
    [InlineData("""{"userId":1,"orderItems":[]}""")]
    public async Task Post_NoOrderItems_Returns400ForOrderItems(string json)
    {
        var response = await Client.PostAsync("/api/orders", Json(json));

        await AssertValidationErrorAsync(response, "OrderItems");
        AssertNothingSaved();
    }

    [Theory]
    [InlineData("""{"userId":1,"orderItems":[null]}""")]
    [InlineData("""{"userId":1,"orderItems":[{"productId":3,"quantity":0}]}""")]
    [InlineData("""{"userId":1,"orderItems":[{"productId":3,"quantity":-1}]}""")]
    [InlineData("""{"userId":1,"orderItems":[{"productId":3}]}""")]
    [InlineData("""{"userId":1,"orderItems":[{"productId":3,"quantity":"many"}]}""")]
    [InlineData("""{"userId":999,"orderItems":[{"productId":3,"quantity":1}]}""")]
    [InlineData("""{"userId":1,"orderItems":[{"productId":3,"quantity":1},{"productId":999,"quantity":1}]}""")]
    [InlineData("""{"userId":1,"orderItems":[""")]
    public async Task Post_InvalidOrder_Returns400AndDoesNotSave(string json)
    {
        var response = await Client.PostAsync("/api/orders", Json(json));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertNothingSaved();
    }

    [Fact]
    public async Task Get_Unknown_Returns404()
    {
        var response = await Client.GetAsync("/api/orders/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private void AssertNothingSaved()
    {
        using var db = Factory.CreateDbContext();
        Assert.Empty(db.Orders);
        Assert.Empty(db.OrderItems);
    }
}
