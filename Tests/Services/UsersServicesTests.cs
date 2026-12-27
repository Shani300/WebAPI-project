using Entities;
using Moq;
using Repository;
using Services;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Services;

// These tests pass the real PasswordStrength, so they check real weak and strong passwords.
public class UsersServicesTests
{
    private const string StrongPassword = "Tr0ub4dor&3-Correct-Horse!";
    private const string WeakPassword = "123";

    private readonly Mock<IUsersRepository> _usersRepository = new();
    private readonly UsersServices _service;

    public UsersServicesTests()
    {
        _service = new UsersServices(_usersRepository.Object, new PasswordStrength(), TestConfiguration.WithMinimumScore());
        _usersRepository.Setup(repository => repository.AddUser(It.IsAny<User>()))
            .ReturnsAsync((User user) => user);
    }

    // Proves the threshold comes from the setting: with a minimum of 0, even "123" is accepted.
    [Fact]
    public async Task SignUp_MinimumScoreZero_AcceptsWeakPassword()
    {
        var service = new UsersServices(_usersRepository.Object, new PasswordStrength(), TestConfiguration.WithMinimumScore(0));
        var user = CreateUser(WeakPassword);

        var result = await service.SignUp(user);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task SignUp_MinimumScoreSettingMissing_ThrowsAndDoesNotSave()
    {
        var service = new UsersServices(_usersRepository.Object, new PasswordStrength(), TestConfiguration.WithMinimumScoreValue(null));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SignUp(CreateUser(StrongPassword)));
        _usersRepository.Verify(repository => repository.AddUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task SignUp_StrongPassword_SavesAndReturnsUser()
    {
        var user = CreateUser(StrongPassword);

        var result = await _service.SignUp(user);

        Assert.Same(user, result);
        _usersRepository.Verify(repository => repository.AddUser(user), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("password")]
    [InlineData("abcabc")]
    public async Task SignUp_WeakPassword_ReturnsNullAndDoesNotSave(string password)
    {
        var result = await _service.SignUp(CreateUser(password));

        Assert.Null(result);
        _usersRepository.Verify(repository => repository.AddUser(It.IsAny<User>()), Times.Never);
    }

    // Known problem: a null password is not rejected cleanly; zxcvbn throws instead.
    // Through the API, [Required] on UserDTORequest.Password stops it first.
    [Fact]
    public async Task SignUp_NullPassword_Throws()
    {
        await Assert.ThrowsAnyAsync<Exception>(() => _service.SignUp(CreateUser(null!)));
        _usersRepository.Verify(repository => repository.AddUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task SignUp_DoesNotCheckForExistingEmail()
    {
        var firstUser = CreateUser(StrongPassword);
        var secondUserWithSameEmail = CreateUser(StrongPassword);

        await _service.SignUp(firstUser);
        var result = await _service.SignUp(secondUserWithSameEmail);

        Assert.Same(secondUserWithSameEmail, result);
        _usersRepository.Verify(repository => repository.AddUser(It.IsAny<User>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Login_KnownUser_ReturnsUser()
    {
        var loginUser = new LoginUser { Email = "a@b.com", Password = StrongPassword };
        var user = CreateUser(StrongPassword);
        _usersRepository.Setup(repository => repository.Login(loginUser)).ReturnsAsync(user);

        var result = await _service.Login(loginUser);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task Login_UnknownUser_ReturnsNull()
    {
        _usersRepository.Setup(repository => repository.Login(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

        var result = await _service.Login(new LoginUser { Email = "nobody@b.com", Password = "x" });

        Assert.Null(result);
    }

    [Fact]
    public async Task GetUserByID_PassesIdAndReturnsRepositoryResult()
    {
        var user = CreateUser(StrongPassword);
        _usersRepository.Setup(repository => repository.GetUserByID(3)).ReturnsAsync(user);

        var result = await _service.GetUserByID(3);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task GetUserByID_Unknown_ReturnsNull()
    {
        _usersRepository.Setup(repository => repository.GetUserByID(It.IsAny<int>())).ReturnsAsync((User)null!);

        var result = await _service.GetUserByID(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateUser_PassesIdAndUserToRepository()
    {
        var user = CreateUser(StrongPassword);
        _usersRepository.Setup(repository => repository.UpdateUser(3, user)).ReturnsAsync(user);

        var result = await _service.UpdateUser(3, user);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task UpdateUser_Unknown_ReturnsNull()
    {
        _usersRepository.Setup(repository => repository.UpdateUser(It.IsAny<int>(), It.IsAny<User>()))
            .ReturnsAsync((User)null!);

        var result = await _service.UpdateUser(99, CreateUser(StrongPassword));

        Assert.Null(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("password")]
    [InlineData("abcabc")]
    public async Task UpdateUser_WeakPassword_ReturnsNullAndDoesNotSave(string password)
    {
        var result = await _service.UpdateUser(3, CreateUser(password));

        Assert.Null(result);
        _usersRepository.Verify(repository => repository.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    // Proves the threshold comes from the setting: with a minimum of 0, even "123" is accepted.
    [Fact]
    public async Task UpdateUser_MinimumScoreZero_AcceptsWeakPassword()
    {
        var service = new UsersServices(_usersRepository.Object, new PasswordStrength(), TestConfiguration.WithMinimumScore(0));
        var user = CreateUser(WeakPassword);
        _usersRepository.Setup(repository => repository.UpdateUser(3, user)).ReturnsAsync(user);

        var result = await service.UpdateUser(3, user);

        Assert.Same(user, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("three")]
    public async Task UpdateUser_MinimumScoreSettingMissingOrInvalid_ThrowsAndDoesNotSave(string? settingValue)
    {
        var service = new UsersServices(_usersRepository.Object, new PasswordStrength(), TestConfiguration.WithMinimumScoreValue(settingValue));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateUser(3, CreateUser(StrongPassword)));
        _usersRepository.Verify(repository => repository.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    private static User CreateUser(string password) => new()
    {
        Email = "a@b.com",
        FirstName = "First",
        LastName = "Last",
        Password = password,
    };
}
