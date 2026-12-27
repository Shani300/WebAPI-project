using AutoMapper;
using DTOs;
using Entities;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Mapping;

public class AutoMappingTests
{
    private readonly IMapper _mapper = TestMapper.Create();

    // AssertConfigurationIsValid fails today, but only because the two request maps leave members
    // the client must not set (Id, Date, OrderSum, navigation properties) on purpose.
    // The profile does not mark them with .Ignore(). This test pins that list, so a member that
    // becomes unmapped by mistake in any map still fails the test.
    [Fact]
    public void Configuration_OnlyRequestMapsHaveUnmappedMembers()
    {
        var exception = Assert.Throws<AutoMapperConfigurationException>(
            () => TestMapper.CreateConfiguration().AssertConfigurationIsValid());

        var unmappedBySource = exception.Errors.ToDictionary(
            error => error.TypeMap.SourceType,
            error => error.UnmappedPropertyNames.Order().ToArray());
        Assert.Equal(2, unmappedBySource.Count);
        Assert.Equal(["Date", "Id", "OrderSum", "User"], unmappedBySource[typeof(OrderDTORequest)]);
        Assert.Equal(["Id", "Order", "OrderId", "Product"], unmappedBySource[typeof(OrderItemDTORequest)]);
    }

    [Fact]
    public void User_ToResponse_CopiesFields()
    {
        var user = new User { Id = 3, Email = "a@b.com", FirstName = "First", LastName = "Last", Password = "secret" };

        var result = _mapper.Map<UserDTOResponse>(user);

        Assert.Equal(new UserDTOResponse(3, "a@b.com", "First", "Last"), result);
    }

    [Fact]
    public void UserRequest_ToUser_CopiesPassword()
    {
        var request = new UserDTORequest("a@b.com", "secret", "First", "Last");

        var result = _mapper.Map<User>(request);

        Assert.Equal("a@b.com", result.Email);
        Assert.Equal("secret", result.Password);
        Assert.Equal("First", result.FirstName);
        Assert.Equal("Last", result.LastName);
    }

    [Fact]
    public void LoginUserDTO_ToLoginUser_CopiesFields()
    {
        var result = _mapper.Map<LoginUser>(new LoginUserDTO("a@b.com", "secret"));

        Assert.Equal("a@b.com", result.Email);
        Assert.Equal("secret", result.Password);
    }

    [Fact]
    public void Product_ToResponse_FlattensCategoryName()
    {
        var product = new Product
        {
            Id = 1, ProductName = "Ball", Price = 20m, Description = "red", ImageName = "1.png",
            Category = new Category { CategoryName = "Toys" },
        };

        var result = _mapper.Map<ProductDTOResponse>(product);

        Assert.Equal("Toys", result.CategoryName);
        Assert.Equal(20m, result.Price);
    }

    // Happens when the repository forgets .Include(product => product.Category).
    [Fact]
    public void Product_WithoutCategory_CategoryNameIsNull()
    {
        var product = new Product { Id = 1, ProductName = "Ball", Price = 20m };

        var result = _mapper.Map<ProductDTOResponse>(product);

        Assert.Null(result.CategoryName);
    }

    [Fact]
    public void OrderItem_ToResponse_TakesNameAndPriceFromProduct()
    {
        var item = new OrderItem
        {
            Id = 1, ProductId = 3, Quantity = 2,
            Product = new Product { Id = 3, ProductName = "Bread", Price = 10m },
        };

        var result = _mapper.Map<OrderItemDTOResponse>(item);

        Assert.Equal(new OrderItemDTOResponse(1, 3, 2, "Bread", 10m), result);
    }

    // Happens when the repository forgets .ThenInclude(item => item.Product).
    [Fact]
    public void OrderItem_WithoutProduct_NameIsNullAndPriceIsZero()
    {
        var item = new OrderItem { Id = 1, ProductId = 3, Quantity = 2 };

        var result = _mapper.Map<OrderItemDTOResponse>(item);

        Assert.Null(result.ProductName);
        Assert.Equal(0m, result.Price);
    }

    [Fact]
    public void OrderRequest_ToOrder_DoesNotSetSumOrDate()
    {
        var request = new OrderDTORequest(1, [new OrderItemDTORequest(3, 2), new OrderItemDTORequest(4, 1)]);

        var result = _mapper.Map<Order>(request);

        Assert.Equal(1, result.UserId);
        Assert.Equal(2, result.OrderItems.Count);
        Assert.Equal(0m, result.OrderSum);
        Assert.Equal(default, result.Date);
    }

    [Fact]
    public void Category_MapsBothWays()
    {
        var category = new Category { Id = 2, CategoryName = "Toys" };

        var dto = _mapper.Map<CategoryDTO>(category);
        var back = _mapper.Map<Category>(dto);

        Assert.Equal(new CategoryDTO(2, "Toys"), dto);
        Assert.Equal("Toys", back.CategoryName);
    }
}
