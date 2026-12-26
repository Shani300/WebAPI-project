using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Zxcvbn;

namespace Services
{
    public class PasswordStrength:IPasswordValidity
    {
        public const string MinimumScoreKey = "PasswordPolicy:MinimumScore";

        // The lowest accepted score lives in appsettings, so it can change without a code change.
        // A missing value fails loudly; reading it as 0 would accept every password.
        public static int GetMinimumScore(IConfiguration configuration)
        {
            if (!int.TryParse(configuration[MinimumScoreKey], out int minimumScore))
                throw new InvalidOperationException($"Setting '{MinimumScoreKey}' is missing or is not a whole number.");
            return minimumScore;
        }

        public int GetPasswordStrength(string password)
        {
            if (password == "")
                return 0;
            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }
    }
}
