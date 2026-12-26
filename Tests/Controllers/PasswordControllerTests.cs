using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers;

public class PasswordControllerTests
{
    private readonly Mock<IPasswordValidity> _passwordValidity = new();
    private readonly PasswordController _controller;

    public PasswordControllerTests()
    {
        _controller = new PasswordController(_passwordValidity.Object);
    }

    [Fact]
    public void Post_ReturnsScoreFromService()
    {
        _passwordValidity.Setup(validity => validity.GetPasswordStrength("Strong-Pass-1")).Returns(4);

        var result = _controller.Post("Strong-Pass-1");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(4, ok.Value);
    }

    // Uses the real PasswordStrength: a mock returns 0 by default, so it would prove nothing here.
    [Fact]
    public void Post_EmptyPassword_Returns0()
    {
        var controller = new PasswordController(new PasswordStrength());

        var result = controller.Post("");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(0, ok.Value);
    }

    [Fact]
    public void Post_NullPassword_Returns400()
    {
        var result = _controller.Post(null!);

        Assert.IsType<BadRequestResult>(result.Result);
    }
}
