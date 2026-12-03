using StudentBudgetApp.Core;

namespace StudentBudgetApp.Tests;

public class BudgetCalculatorTests
{
    // Worked example from the analysis (section 6): Tuesday 13 October 2026
    private static BudgetResult CalculateExample()
    {
        return BudgetCalculator.Calculate(950.00m, 510.00m, 190.00m, 4.50m, new DateTime(2026, 10, 13));
    }

    [Fact]
    public void WorkedExample_DisposableAndRemaining()
    {
        BudgetResult result = CalculateExample();

        Assert.Equal(440.00m, result.Disposable);
        Assert.Equal(245.50m, result.Remaining);
    }

    [Fact]
    public void WorkedExample_DailyLimitIsRoundedDown()
    {
        BudgetResult result = CalculateExample();

        Assert.Equal(13.15m, result.DailyLimit);
    }

    [Fact]
    public void WorkedExample_LeftToday()
    {
        BudgetResult result = CalculateExample();

        Assert.Equal(8.65m, result.LeftToday);
    }

    [Fact]
    public void WorkedExample_WeeklyLimit()
    {
        BudgetResult result = CalculateExample();

        Assert.Equal(74.40m, result.WeeklyLimit);
    }

    [Fact]
    public void WorkedExample_StatusIsOnTrack()
    {
        BudgetResult result = CalculateExample();

        Assert.Equal("On track", result.MonthStatus);
        Assert.Equal("", result.Message);
    }

    [Fact]
    public void ExpensesToday_DoNotChangeDailyLimit()
    {
        DateTime today = new DateTime(2026, 10, 13);

        BudgetResult withoutCoffee = BudgetCalculator.Calculate(950.00m, 510.00m, 190.00m, 0m, today);
        BudgetResult withCoffee = BudgetCalculator.Calculate(950.00m, 510.00m, 190.00m, 4.50m, today);

        Assert.Equal(withoutCoffee.DailyLimit, withCoffee.DailyLimit);
        Assert.Equal(withoutCoffee.LeftToday - 4.50m, withCoffee.LeftToday);
    }

    [Theory]
    [InlineData(13.157894, 13.15)]
    [InlineData(13.159, 13.15)]
    [InlineData(13.15, 13.15)]
    [InlineData(0.009, 0.00)]
    public void RoundDown_AlwaysRoundsDownToCents(double amount, double expected)
    {
        decimal result = BudgetCalculator.RoundDown((decimal)amount);

        Assert.Equal((decimal)expected, result);
    }

    [Theory]
    [InlineData(194.50, "On track")]
    [InlineData(330.00, "Careful")]
    [InlineData(352.00, "Careful")]
    [InlineData(440.00, "Careful")]
    [InlineData(462.00, "Over budget")]
    public void GetStatus_UsesColourThresholds(double spent, string expected)
    {
        string status = BudgetCalculator.GetStatus((decimal)spent, 440.00m);

        Assert.Equal(expected, status);
    }

    [Fact]
    public void OverBudget_LimitsAreZeroAndMessageIsShown()
    {
        BudgetResult result = BudgetCalculator.Calculate(950.00m, 510.00m, 400.00m, 50.00m, new DateTime(2026, 10, 13));

        Assert.Equal(-10.00m, result.Remaining);
        Assert.Equal(0m, result.DailyLimit);
        Assert.Equal(0m, result.WeeklyLimit);
        Assert.Equal("Over budget", result.MonthStatus);
        Assert.Equal("Over budget by 10.00 EUR", result.Message);
    }

    [Fact]
    public void FixedCostsHigherThanIncome_ShowsMessage()
    {
        BudgetResult result = BudgetCalculator.Calculate(400.00m, 510.00m, 0m, 0m, new DateTime(2026, 10, 13));

        Assert.Equal("Fixed costs are higher than income", result.Message);
        Assert.Equal(0m, result.DailyLimit);
    }

    [Fact]
    public void NoIncome_AsksToAddIncome()
    {
        BudgetResult result = BudgetCalculator.Calculate(0m, 510.00m, 0m, 0m, new DateTime(2026, 10, 13));

        Assert.Equal("Add your income for this month", result.Message);
    }

    [Theory]
    [InlineData(2026, 10, 12, 20, 7)]
    [InlineData(2026, 10, 13, 19, 6)]
    [InlineData(2026, 10, 18, 14, 1)]
    [InlineData(2026, 10, 28, 4, 4)]
    public void GetDaysLeftInWeek_StopsAtSundayAndMonthEnd(int year, int month, int day, int daysLeftInMonth, int expected)
    {
        int days = BudgetCalculator.GetDaysLeftInWeek(new DateTime(year, month, day), daysLeftInMonth);

        Assert.Equal(expected, days);
    }

    [Fact]
    public void OneOffItem_CountsOnlyInItsOwnMonth()
    {
        DateTime october = new DateTime(2026, 10, 1);

        Assert.True(BudgetCalculator.CountsInMonth(october, null, false, october));
        Assert.False(BudgetCalculator.CountsInMonth(october, null, false, new DateTime(2026, 9, 1)));
        Assert.False(BudgetCalculator.CountsInMonth(october, null, false, new DateTime(2026, 11, 1)));
    }

    [Fact]
    public void RepeatingItem_CountsFromStartMonthOn()
    {
        DateTime september = new DateTime(2026, 9, 1);

        Assert.False(BudgetCalculator.CountsInMonth(september, null, true, new DateTime(2026, 8, 1)));
        Assert.True(BudgetCalculator.CountsInMonth(september, null, true, september));
        Assert.True(BudgetCalculator.CountsInMonth(september, null, true, new DateTime(2027, 3, 1)));
    }

    [Fact]
    public void RepeatingItemWithEndMonth_KeepsEarlierMonthsOnly()
    {
        DateTime september = new DateTime(2026, 9, 1);
        DateTime october = new DateTime(2026, 10, 1);

        // Old rent of 450 ended in September when it was changed in October
        Assert.True(BudgetCalculator.CountsInMonth(september, september, true, september));
        Assert.False(BudgetCalculator.CountsInMonth(september, september, true, october));
    }
}