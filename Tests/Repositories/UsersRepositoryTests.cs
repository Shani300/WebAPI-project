using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Repositories;

public class UsersRepositoryTests
{
    private const string Email = "user@shop.com";
    private const string Password = "Secret-Pass-123";

    private readonly DbContextOptions<MyShopContext> _options = TestDb.CreateOptions();

    [Fact]
    public async Task Login_CorrectEmailAndPassword_ReturnsUser()
    {
        int userId = await SeedUserAsync();

        var result = await CreateRepository().Login(new LoginUser { Email = Email, Password = Password });

        Assert.NotNull(result);
        Assert.Equal(userId, result.Id);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        await SeedUserAsync();

        var result = await CreateRepository().Login(new LoginUser { Email = Email, Password = "wrong" });

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_UnknownEmail_ReturnsNull()
    {
        await SeedUserAsync();

        var result = await CreateRepository().Login(new LoginUser { Email = "nobody@shop.com", Password = Password });

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_EmptyDatabase_ReturnsNull()
    {
        var result = await CreateRepository().Login(new LoginUser { Email = Email, Password = Password });

        Assert.Null(result);
    }

    [Fact]
    public async Task AddUser_SavesUserAndAssignsId()
    {
        var user = CreateUser();

        var result = await CreateRepository().AddUser(user);

        Assert.True(result.Id > 0);
        using var db = new MyShopContext(_options);
        Assert.NotNull(await db.Users.FindAsync(result.Id));
    }

    [Fact]
    public async Task UpdateUser_ExistingId_SavesChanges()
    {
        int userId = await SeedUserAsync();
        var changes = CreateUser();
        changes.FirstName = "Changed";

        var result = await CreateRepository().UpdateUser(userId, changes);

        Assert.NotNull(result);
        using var db = new MyShopContext(_options);
        var saved = await db.Users.FindAsync(userId);
        Assert.Equal("Changed", saved!.FirstName);
    }

    // UsersController.Put loads the user and then updates it with the same DbContext.
    // Attaching a second object with the same id would throw here.
    [Fact]
    public async Task UpdateUser_AfterGetUserByIDOnSameContext_SavesChanges()
    {
        int userId = await SeedUserAsync();
        var changes = CreateUser();
        changes.FirstName = "Changed";
        var repository = CreateRepository();
        await repository.GetUserByID(userId);

        await repository.UpdateUser(userId, changes);

        using var db = new MyShopContext(_options);
        var saved = await db.Users.FindAsync(userId);
        Assert.Equal("Changed", saved!.FirstName);
    }

    [Fact]
    public async Task UpdateUser_UnknownId_ReturnsNull()
    {
        await SeedUserAsync();

        var result = await CreateRepository().UpdateUser(999, CreateUser());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateUser_IdInBodyIsIgnored_RouteIdIsUsed()
    {
        int userId = await SeedUserAsync();
        var changes = CreateUser();
        changes.Id = 999;

        var result = await CreateRepository().UpdateUser(userId, changes);

        Assert.Equal(userId, result.Id);
        using var db = new MyShopContext(_options);
        Assert.Null(await db.Users.FindAsync(999));
        Assert.Equal(1, await db.Users.CountAsync());
    }

    [Fact]
    public async Task GetUserByID_Exists_ReturnsUser()
    {
        int userId = await SeedUserAsync();

        var result = await CreateRepository().GetUserByID(userId);

        Assert.NotNull(result);
        Assert.Equal(Email, result.Email);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetUserByID_UnknownZeroOrNegative_ReturnsNull(int id)
    {
        await SeedUserAsync();

        var result = await CreateRepository().GetUserByID(id);

        Assert.Null(result);
    }

    private UsersRepository CreateRepository() => new(new MyShopContext(_options));

    private static User CreateUser() => new()
    {
        Email = Email,
        Password = Password,
        FirstName = "Test",
        LastName = "User",
    };

    private async Task<int> SeedUserAsync()
    {
        using var db = new MyShopContext(_options);
        var user = CreateUser();
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }
}
