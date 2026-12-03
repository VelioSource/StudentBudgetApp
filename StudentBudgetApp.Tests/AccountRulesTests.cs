using System.Text.RegularExpressions;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Tests;

public class AccountRulesTests
{
    [Theory]
    [InlineData("student123", true)]
    [InlineData("Password1", true)]
    [InlineData("abcdefgh", false)]
    [InlineData("12345678", false)]
    [InlineData("abc123", false)]
    public void PasswordPattern_FollowsBR16(string password, bool expected)
    {
        bool isValid = Regex.IsMatch(password, AccountRules.PasswordPattern);

        Assert.Equal(expected, isValid);
    }
}