using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Moq;
using Repository;
using Services;
using WebApi.Controllers;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Controllers;

public class OrdersControllerTests
{
    private const int OrderId = 7;

    private readonly Mock<IOrdersServices> _ordersServices = new();
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _controller = new OrdersController(_ordersServices.Object, TestMapper.Create());
    }

    [Fact]
    public async Task Get_Exists_Returns200WithItemsProductNameAndPrice()
    {
        _ordersServices.Setup(service => service.GetOrderById(OrderId)).ReturnsAsync(CreateSavedOrder());

        var result = await _controller.Get(OrderId);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var order = Assert.IsType<OrderDTOResponse>(ok.Value);
        Assert.Equal(OrderId, order.Id);
        Assert.Equal(20m, order.OrderSum);
        var item = Assert.Single(order.OrderItems);
        Assert.Equal("Bread", item.ProductName);
        Assert.Equal(10m, item.Price);
        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public async Task Get_Unknown_Returns404()
    {
        _ordersServices.Setup(service => service.GetOrderById(It.IsAny<int>())).ReturnsAsync((Order)null!);

        var result = await _controller.Get(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Post_Success_Returns201WithRouteToGet()
    {
        _ordersServices.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateSavedOrder());

        var result = await _controller.Post(CreateRequest());

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(OrdersController.Get), created.ActionName);
        Assert.Equal(OrderId, created.RouteValues!["id"]);
        Assert.IsType<OrderDTOResponse>(created.Value);
    }

    [Fact]
    public async Task Post_MapsRequestToOrderForService()
    {
        _ordersServices.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateSavedOrder());

        await _controller.Post(CreateRequest());

        _ordersServices.Verify(service => service.AddOrder(It.Is<Order>(order =>
            order.UserId == 1 &&
            order.OrderItems.Count == 1 &&
            order.OrderItems.First().ProductId == 3 &&
            order.OrderItems.First().Quantity == 2)), Times.Once);
    }

    [Fact]
    public async Task Post_UnknownUserOrProduct_Returns400WithMessage()
    {
        _ordersServices.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order)null!);

        var result = await _controller.Post(CreateRequest());

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Unknown user or product", badRequest.Value);
    }

    // "orderItems": [null] passes the DTO validation, because [MinLength(1)] only counts the items.
    // Uses the real OrdersServices, so the null can be rejected either in the controller or in the service.
    [Fact]
    public async Task Post_NullOrderItem_Returns400AndDoesNotSave()
    {
        var ordersRepository = new Mock<IOrdersRepository>();
        var productsRepository = new Mock<IProductsRepository>();
        var usersRepository = new Mock<IUsersRepository>();
        // The user exists, so a 400 can only come from the null item.
        usersRepository.Setup(repository => repository.GetUserByID(1)).ReturnsAsync(new User { Id = 1 });
        productsRepository.Setup(repository => repository.GetProductsByIds(It.IsAny<IEnumerable<int>>())).ReturnsAsync([]);
        var service = new OrdersServices(ordersRepository.Object, productsRepository.Object, usersRepository.Object);
        var controller = new OrdersController(service, TestMapper.Create());

        var result = await controller.Post(new OrderDTORequest(1, [null!]));

        var response = Assert.IsAssignableFrom<IStatusCodeActionResult>(result.Result);
        Assert.Equal(400, response.StatusCode);
        ordersRepository.Verify(repository => repository.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Post_NullOrderItems_Returns400AndDoesNotCallService()
    {
        var result = await _controller.Post(new OrderDTORequest(1, null!));

        Assert.IsType<BadRequestResult>(result.Result);
        _ordersServices.Verify(service => service.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    private static OrderDTORequest CreateRequest() => new(1, [new OrderItemDTORequest(3, 2)]);

    private static Order CreateSavedOrder()
    {
        var order = new Order { Id = OrderId, UserId = 1, OrderSum = 20m, Date = DateTime.Now };
        order.OrderItems.Add(new OrderItem
        {
            Id = 1,
            ProductId = 3,
            Quantity = 2,
            Product = new Product { Id = 3, ProductName = "Bread", Price = 10m },
        });
        return order;
    }
}
