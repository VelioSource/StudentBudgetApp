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
}