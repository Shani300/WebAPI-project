using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DTOs;
using Entities;

namespace WebApi.Tests.Integration;

public class UsersApiTests : IntegrationTestBase
{
    private const int UserId = 5;
    private const string Email = "a@b.com";
    private const string StrongPassword = "Tr0ub4dor&3-Correct-Horse!";
    private const string WeakPassword = "123";

    // Each case breaks one field and leaves the others valid.
    public static TheoryData<string, string> InvalidUsers => new()
    {
        { """{"password":"Tr0ub4dor&3-Correct-Horse!","firstName":"F","lastName":"L"}""", "Email" },
        { """{"email":null,"password":"Tr0ub4dor&3-Correct-Horse!","firstName":"F","lastName":"L"}""", "Email" },
        { """{"email":"not-an-email","password":"Tr0ub4dor&3-Correct-Horse!","firstName":"F","lastName":"L"}""", "Email" },
        { """{"email":"a@b.com","firstName":"F","lastName":"L"}""", "Password" },
        { """{"email":"a@b.com","password":"","firstName":"F","lastName":"L"}""", "Password" },
        { """{"email":"a@b.com","password":"Tr0ub4dor&3-Correct-Horse!","lastName":"L"}""", "FirstName" },
        { """{"email":"a@b.com","password":"Tr0ub4dor&3-Correct-Horse!","firstName":"   ","lastName":"L"}""", "FirstName" },
        { """{"email":"a@b.com","password":"Tr0ub4dor&3-Correct-Horse!","firstName":"F"}""", "LastName" },
    };

    [Fact]
    public async Task SignUp_ValidUser_Returns201AndLocationLeadsToTheUser()
    {
        var response = await Client.PostAsJsonAsync("/api/users/signUp", CreateRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadAsync<UserDTOResponse>(response);
        Assert.True(created.Id > 0);
        Assert.NotNull(response.Headers.Location);
        var fetched = await Client.GetFromJsonAsync<UserDTOResponse>(response.Headers.Location);
        Assert.Equal(created, fetched);
    }

    [Fact]
    public async Task SignUp_IdInBody_IsIgnored()
    {
        var response = await Client.PostAsJsonAsync("/api/users/signUp",
            new { id = 999, email = Email, password = StrongPassword, firstName = "F", lastName = "L" });

        var created = await ReadAsync<UserDTOResponse>(response);
        Assert.NotEqual(999, created.Id);
    }

    [Theory]
    [MemberData(nameof(InvalidUsers))]
    public async Task SignUp_InvalidField_Returns400AndDoesNotSave(string json, string invalidField)
    {
        var response = await Client.PostAsync("/api/users/signUp", Json(json));

        await AssertValidationErrorAsync(response, invalidField);
        using var db = Factory.CreateDbContext();
        Assert.Empty(db.Users);
    }

    // The minimum score comes from the real appsettings files.
    [Fact]
    public async Task SignUp_WeakPassword_Returns400AndDoesNotSave()
    {
        var response = await Client.PostAsJsonAsync("/api/users/signUp", CreateRequest(password: WeakPassword));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var db = Factory.CreateDbContext();
        Assert.Empty(db.Users);
    }

    [Fact]
    public async Task Login_AfterSignUp_Returns200WithTheSameUser()
    {
        var signUpResponse = await Client.PostAsJsonAsync("/api/users/signUp", CreateRequest());
        var created = await ReadAsync<UserDTOResponse>(signUpResponse);

        var response = await Client.PostAsJsonAsync("/api/users/login", new LoginUserDTO(Email, StrongPassword));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created, await ReadAsync<UserDTOResponse>(response));
    }

    // home.js depends on 404 here.
    [Theory]
    [InlineData(Email, "wrong")]
    [InlineData("other@b.com", StrongPassword)]
    public async Task Login_WrongDetails_Returns404(string email, string password)
    {
        Seed(CreateUser());

        var response = await Client.PostAsJsonAsync("/api/users/login", new LoginUserDTO(email, password));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("""{"password":"x"}""", "Email")]
    [InlineData("""{"email":"a@b.com"}""", "Password")]
    public async Task Login_MissingField_Returns400(string json, string missingField)
    {
        var response = await Client.PostAsync("/api/users/login", Json(json));

        await AssertValidationErrorAsync(response, missingField);
    }

    // Checks the JSON itself: the front end reads these names, and the password must not be among them.
    [Fact]
    public async Task Get_Exists_ReturnsOnlyThePublicFieldsInCamelCase()
    {
        Seed(CreateUser());

        var json = await Client.GetFromJsonAsync<JsonElement>($"/api/users/{UserId}");

        Assert.Equal(["email", "firstName", "id", "lastName"],
            json.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
        Assert.Equal(Email, json.GetProperty("email").GetString());
    }

    [Fact]
    public async Task Get_Unknown_Returns404()
    {
        var response = await Client.GetAsync("/api/users/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_IdIsNotANumber_Returns400()
    {
        var response = await Client.GetAsync("/api/users/abc");

        await AssertValidationErrorAsync(response, "id");
    }

    [Fact]
    public async Task Put_ValidUser_Returns204AndSavesChanges()
    {
        Seed(CreateUser());

        var response = await Client.PutAsJsonAsync($"/api/users/{UserId}", CreateRequest(firstName: "New"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updated = await Client.GetFromJsonAsync<UserDTOResponse>($"/api/users/{UserId}");
        Assert.Equal("New", updated!.FirstName);
    }

    [Fact]
    public async Task Put_UnknownUser_Returns404()
    {
        var response = await Client.PutAsJsonAsync("/api/users/999", CreateRequest());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_WeakPassword_Returns400AndKeepsTheOldUser()
    {
        Seed(CreateUser());

        var response = await Client.PutAsJsonAsync($"/api/users/{UserId}",
            CreateRequest(password: WeakPassword, firstName: "New"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertUserIsUnchanged();
    }

    [Theory]
    [MemberData(nameof(InvalidUsers))]
    public async Task Put_InvalidField_Returns400AndKeepsTheOldUser(string json, string invalidField)
    {
        Seed(CreateUser());

        var response = await Client.PutAsync($"/api/users/{UserId}", Json(json));

        await AssertValidationErrorAsync(response, invalidField);
        AssertUserIsUnchanged();
    }

    // Users cannot be deleted, because their orders reference them.
    [Fact]
    public async Task Delete_IsNotAllowed()
    {
        Seed(CreateUser());

        var response = await Client.DeleteAsync($"/api/users/{UserId}");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    private void AssertUserIsUnchanged()
    {
        using var db = Factory.CreateDbContext();
        var user = Assert.Single(db.Users);
        Assert.Equal("First", user.FirstName);
        Assert.Equal(StrongPassword, user.Password);
    }

    private static UserDTORequest CreateRequest(string password = StrongPassword, string firstName = "First") =>
        new(Email, password, firstName, "Last");

    private static User CreateUser() => new()
    {
        Id = UserId,
        Email = Email,
        Password = StrongPassword,
        FirstName = "First",
        LastName = "Last",
    };
}
