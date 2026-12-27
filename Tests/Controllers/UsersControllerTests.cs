using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Controllers;

public class UsersControllerTests
{
    private const int UserId = 5;

    private readonly Mock<IUsersServices> _usersServices = new();
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _controller = new UsersController(_usersServices.Object, NullLogger<UsersController>.Instance, TestMapper.Create());
    }

    [Fact]
    public async Task Get_Exists_Returns200WithUser()
    {
        _usersServices.Setup(service => service.GetUserByID(UserId)).ReturnsAsync(CreateUser());

        var result = await _controller.Get(UserId);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var user = Assert.IsType<UserDTOResponse>(ok.Value);
        Assert.Equal(UserId, user.Id);
        Assert.Equal("a@b.com", user.Email);
    }

    [Fact]
    public void UserDTOResponse_HasNoPassword()
    {
        Assert.Null(typeof(UserDTOResponse).GetProperty(nameof(User.Password)));
    }

    [Theory]
    [InlineData(999)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Get_Unknown_Returns404(int id)
    {
        _usersServices.Setup(service => service.GetUserByID(It.IsAny<int>())).ReturnsAsync((User)null!);

        var result = await _controller.Get(id);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task PostLogin_CorrectDetails_Returns200WithUser()
    {
        _usersServices.Setup(service => service.Login(It.Is<LoginUser>(login =>
                login.Email == "a@b.com" && login.Password == "pass")))
            .ReturnsAsync(CreateUser());

        var result = await _controller.PostLogin(new LoginUserDTO("a@b.com", "pass"));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<UserDTOResponse>(ok.Value);
    }

    [Fact]
    public async Task PostLogin_WrongDetails_Returns404()
    {
        _usersServices.Setup(service => service.Login(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

        var result = await _controller.PostLogin(new LoginUserDTO("a@b.com", "wrong"));

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Post_SignUpSucceeds_Returns201WithRouteToGet()
    {
        _usersServices.Setup(service => service.SignUp(It.IsAny<User>())).ReturnsAsync(CreateUser());

        var result = await _controller.Post(CreateRequest());

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(UsersController.Get), created.ActionName);
        Assert.Equal(UserId, created.RouteValues!["id"]);
        Assert.IsType<UserDTOResponse>(created.Value);
    }

    [Fact]
    public async Task Post_MapsRequestIncludingPasswordToService()
    {
        _usersServices.Setup(service => service.SignUp(It.IsAny<User>())).ReturnsAsync(CreateUser());

        await _controller.Post(CreateRequest());

        _usersServices.Verify(service => service.SignUp(It.Is<User>(user =>
            user.Email == "a@b.com" && user.Password == "Strong-Pass-1" &&
            user.FirstName == "First" && user.LastName == "Last")), Times.Once);
    }

    [Fact]
    public async Task Post_SignUpRejected_Returns400()
    {
        _usersServices.Setup(service => service.SignUp(It.IsAny<User>())).ReturnsAsync((User)null!);

        var result = await _controller.Post(CreateRequest());

        Assert.IsType<BadRequestResult>(result.Result);
    }

    // The user exists, so null from the service means the password is too weak.
    [Fact]
    public async Task Put_UpdateRejected_Returns400()
    {
        _usersServices.Setup(service => service.GetUserByID(UserId)).ReturnsAsync(CreateUser());
        _usersServices.Setup(service => service.UpdateUser(UserId, It.IsAny<User>())).ReturnsAsync((User)null!);

        var result = await _controller.Put(UserId, CreateRequest());

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Put_UnknownUser_Returns404AndDoesNotUpdate()
    {
        _usersServices.Setup(service => service.GetUserByID(It.IsAny<int>())).ReturnsAsync((User)null!);

        var result = await _controller.Put(999, CreateRequest());

        Assert.IsType<NotFoundResult>(result);
        _usersServices.Verify(service => service.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Put_Success_Returns204AndPassesRouteId()
    {
        _usersServices.Setup(service => service.GetUserByID(UserId)).ReturnsAsync(CreateUser());
        _usersServices.Setup(service => service.UpdateUser(UserId, It.IsAny<User>())).ReturnsAsync(CreateUser());

        var result = await _controller.Put(UserId, CreateRequest());

        Assert.IsType<NoContentResult>(result);
        _usersServices.Verify(service => service.UpdateUser(UserId, It.IsAny<User>()), Times.Once);
    }

    private static User CreateUser() => new()
    {
        Id = UserId,
        Email = "a@b.com",
        FirstName = "First",
        LastName = "Last",
        Password = "Strong-Pass-1",
    };

    private static UserDTORequest CreateRequest() => new("a@b.com", "Strong-Pass-1", "First", "Last");
}
