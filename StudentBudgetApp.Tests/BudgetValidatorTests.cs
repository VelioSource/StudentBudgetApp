using StudentBudgetApp.Core;

namespace StudentBudgetApp.Tests;

public class BudgetValidatorTests
{
    [Theory]
    [InlineData("4.50", 4.50)]
    [InlineData("4,50", 4.50)]
    [InlineData(" 12 ", 12)]
    [InlineData("0.01", 0.01)]
    [InlineData("10000", 10000)]
    public void TryParseAmount_AcceptsValidAmounts(string text, double expected)
    {
        bool isValid = BudgetValidator.TryParseAmount(text, out decimal amount);

        Assert.True(isValid);
        Assert.Equal((decimal)expected, amount);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("4.505")]
    [InlineData("10000.01")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParseAmount_RejectsInvalidAmounts(string? text)
    {
        bool isValid = BudgetValidator.TryParseAmount(text, out _);

        Assert.False(isValid);
    }

    [Theory]
    [InlineData(4.50, true)]
    [InlineData(0.01, true)]
    [InlineData(10000, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(10000.01, false)]
    [InlineData(4.505, false)]
    public void IsValidAmount_FollowsBR03(double amount, bool expected)
    {
        bool isValid = BudgetValidator.IsValidAmount((decimal)amount);

        Assert.Equal(expected, isValid);
    }
}