using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services;

public class OrdersServicesTests
{
    private const int ExistingUserId = 1;
    private const int UnknownUserId = 99;
    private const int ProductId = 5;
    private const int SecondProductId = 6;
    private const int UnknownProductId = 404;
    private const decimal ProductPrice = 10m;
    private const decimal SecondProductPrice = 2.5m;

    private readonly Mock<IOrdersRepository> _ordersRepository = new();
    private readonly Mock<IProductsRepository> _productsRepository = new();
    private readonly Mock<IUsersRepository> _usersRepository = new();
    private readonly OrdersServices _service;

    public OrdersServicesTests()
    {
        _service = new OrdersServices(_ordersRepository.Object, _productsRepository.Object, _usersRepository.Object);

        _usersRepository.Setup(repository => repository.GetUserByID(ExistingUserId)).ReturnsAsync(new User());
        // Like the real repository: returns only the requested products that exist.
        _productsRepository.Setup(repository => repository.GetProductsByIds(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync((IEnumerable<int> ids) => AllProducts().Where(product => ids.Contains(product.Id)).ToList());
        _ordersRepository.Setup(repository => repository.AddOrder(It.IsAny<Order>()))
            .ReturnsAsync((Order order) => order);
    }

    [Fact]
    public async Task AddOrder_UnknownUser_ReturnsNull()
    {
        var order = CreateOrder(UnknownUserId, (ProductId, 1));

        var result = await _service.AddOrder(order);

        Assert.Null(result);
        VerifyOrderNotSaved();
    }

    [Fact]
    public async Task AddOrder_UnknownProduct_ReturnsNull()
    {
        var order = CreateOrder(ExistingUserId, (UnknownProductId, 1));

        var result = await _service.AddOrder(order);

        Assert.Null(result);
        VerifyOrderNotSaved();
    }

    [Fact]
    public async Task AddOrder_OneOfSeveralProductsUnknown_ReturnsNull()
    {
        var order = CreateOrder(ExistingUserId, (ProductId, 1), (UnknownProductId, 1));

        var result = await _service.AddOrder(order);

        Assert.Null(result);
        VerifyOrderNotSaved();
    }

    [Fact]
    public async Task AddOrder_CalculatesSumFromDbPrices()
    {
        var order = CreateOrder(ExistingUserId, (ProductId, 3));

        var result = await _service.AddOrder(order);

        Assert.NotNull(result);
        Assert.Equal(ProductPrice * 3, result.OrderSum);
    }

    [Fact]
    public async Task AddOrder_SeveralProducts_SumsEveryLine()
    {
        var order = CreateOrder(ExistingUserId, (ProductId, 3), (SecondProductId, 4));

        var result = await _service.AddOrder(order);

        Assert.NotNull(result);
        Assert.Equal(ProductPrice * 3 + SecondProductPrice * 4, result.OrderSum);
    }

    [Fact]
    public async Task AddOrder_SameProductOnTwoLines_CountsBothLines()
    {
        var order = CreateOrder(ExistingUserId, (ProductId, 1), (ProductId, 2));

        var result = await _service.AddOrder(order);

        Assert.NotNull(result);
        Assert.Equal(ProductPrice * 3, result.OrderSum);
    }

    [Fact]
    public async Task AddOrder_SetsDateOnServer()
    {
        var order = CreateOrder(ExistingUserId, (ProductId, 1));
        var before = DateTime.Now;

        var result = await _service.AddOrder(order);

        Assert.NotNull(result);
        Assert.InRange(result.Date, before, DateTime.Now);
    }

    [Fact]
    public async Task AddOrder_IgnoresSumAndDateSentByClient()
    {
        var order = CreateOrder(ExistingUserId, (ProductId, 1));
        order.OrderSum = 999m;
        order.Date = new DateTime(2000, 1, 1);

        var result = await _service.AddOrder(order);

        Assert.NotNull(result);
        Assert.Equal(ProductPrice, result.OrderSum);
        Assert.NotEqual(new DateTime(2000, 1, 1), result.Date);
    }

    [Fact]
    public async Task AddOrder_NoItems_ReturnsNull()
    {
        var order = CreateOrder(ExistingUserId);

        var result = await _service.AddOrder(order);

        Assert.Null(result);
        VerifyOrderNotSaved();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task AddOrder_ZeroOrNegativeQuantity_ReturnsNull(int quantity)
    {
        var order = CreateOrder(ExistingUserId, (ProductId, quantity));

        var result = await _service.AddOrder(order);

        Assert.Null(result);
        VerifyOrderNotSaved();
    }

    [Fact]
    public async Task GetOrderById_Exists_ReturnsOrder()
    {
        var order = new Order { Id = 7 };
        _ordersRepository.Setup(repository => repository.GetOrderById(7)).ReturnsAsync(order);

        var result = await _service.GetOrderById(7);

        Assert.Same(order, result);
    }

    [Fact]
    public async Task GetOrderById_Unknown_ReturnsNull()
    {
        _ordersRepository.Setup(repository => repository.GetOrderById(It.IsAny<int>())).ReturnsAsync((Order)null!);

        var result = await _service.GetOrderById(UnknownProductId);

        Assert.Null(result);
    }

    private static List<Product> AllProducts() =>
    [
        new() { Id = ProductId, Price = ProductPrice },
        new() { Id = SecondProductId, Price = SecondProductPrice },
    ];

    private static Order CreateOrder(int userId, params (int ProductId, int Quantity)[] lines)
    {
        var order = new Order { UserId = userId };
        foreach (var (productId, quantity) in lines)
            order.OrderItems.Add(new OrderItem { ProductId = productId, Quantity = quantity });
        return order;
    }

    private void VerifyOrderNotSaved() =>
        _ordersRepository.Verify(repository => repository.AddOrder(It.IsAny<Order>()), Times.Never);
}
