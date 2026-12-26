using Services;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Services;

public class PasswordStrengthTests
{
    // The app accepts a password only when the score is above this.
    private const int MinimumRejectedScore = TestConfiguration.DefaultMinimumScore - 1;
    private const int MaxScore = 4;

    private readonly PasswordStrength _passwordStrength = new();

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(4)]
    public void GetMinimumScore_ReadsValueFromSetting(int minimumScore)
    {
        int result = PasswordStrength.GetMinimumScore(TestConfiguration.WithMinimumScore(minimumScore));

        Assert.Equal(minimumScore, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("three")]
    [InlineData("2.5")]
    public void GetMinimumScore_MissingOrNotAWholeNumber_Throws(string? settingValue)
    {
        var configuration = TestConfiguration.WithMinimumScoreValue(settingValue);

        var exception = Assert.Throws<InvalidOperationException>(() => PasswordStrength.GetMinimumScore(configuration));
        Assert.Contains(PasswordStrength.MinimumScoreKey, exception.Message);
    }

    [Theory]
    [InlineData("Tr0ub4dor&3-Correct-Horse!")]
    [InlineData("correct horse battery staple")]
    public void GetPasswordStrength_StrongPassword_IsAccepted(string password)
    {
        int score = _passwordStrength.GetPasswordStrength(password);

        Assert.True(score > MinimumRejectedScore, $"Score was {score}");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("password")]
    [InlineData("qwerty")]
    [InlineData("aaaaaaaa")]
    public void GetPasswordStrength_WeakPassword_IsRejected(string password)
    {
        int score = _passwordStrength.GetPasswordStrength(password);

        Assert.True(score <= MinimumRejectedScore, $"Score was {score}");
    }

    // zxcvbn itself crashes on an empty string, so PasswordStrength answers 0 without calling it.
    [Fact]
    public void GetPasswordStrength_EmptyString_Returns0()
    {
        Assert.Equal(0, _passwordStrength.GetPasswordStrength(""));
    }

    [Fact]
    public void GetPasswordStrength_Null_Throws()
    {
        // Known problem: null is not handled; zxcvbn throws instead of returning 0.
        Assert.ThrowsAny<Exception>(() => _passwordStrength.GetPasswordStrength(null!));
    }

    [Fact]
    public void GetPasswordStrength_VeryLongPassword_IsAccepted()
    {
        string password = string.Concat(Enumerable.Range(0, 50).Select(index => $"x{index}#"));

        int score = _passwordStrength.GetPasswordStrength(password);

        Assert.True(score > MinimumRejectedScore, $"Score was {score}");
    }

    [Theory]
    [InlineData("שלום")]
    [InlineData("סיסמה-ארוכה-עם-מספרים-2024!")]
    [InlineData("пароль🙂")]
    public void GetPasswordStrength_NonLatinCharacters_ReturnsValidScore(string password)
    {
        int score = _passwordStrength.GetPasswordStrength(password);

        Assert.InRange(score, 0, MaxScore);
    }
}
