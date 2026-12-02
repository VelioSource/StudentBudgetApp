using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace StudentBudgetApp.Core;

public static class BudgetCalculator
{
    public static BudgetResult Calculate(
        decimal income,
        decimal fixedCosts,
        decimal spentBeforeToday,
        decimal spentToday,
        DateTime today)
    {
        BudgetResult result = new BudgetResult();

        result.Income = income;
        result.FixedCosts = fixedCosts;
        result.Disposable = income - fixedCosts;
        result.Spent = spentBeforeToday + spentToday;
        result.Remaining = result.Disposable - result.Spent;

        int daysLeftInMonth = DateTime.DaysInMonth(today.Year, today.Month) - today.Day + 1;
        int daysLeftInWeek = GetDaysLeftInWeek(today, daysLeftInMonth);

        // BR-12: no money left means the limits are 0
        if (result.Remaining > 0)
        {
            result.DailyLimit = RoundDown((result.Disposable - spentBeforeToday) / daysLeftInMonth);
            result.WeeklyLimit = result.DailyLimit * daysLeftInWeek - spentToday;
        }

        result.LeftToday = result.DailyLimit - spentToday;

        if (result.Disposable > 0)
        {
            result.MonthUsed = result.Spent / result.Disposable;
        }
        else
        {
            result.MonthUsed = 1;
        }

        if (result.Remaining <= 0)
        {
            result.MonthStatus = "Over budget";
            result.TodayStatus = "Over budget";
        }
        else
        {
            result.MonthStatus = GetStatus(result.Spent, result.Disposable);
            result.TodayStatus = GetStatus(spentToday, result.DailyLimit);
        }

        if (income <= 0)
        {
            result.Message = "Add your income for this month";
        }
        else if (fixedCosts > income)
        {
            result.Message = "Fixed costs are higher than income";
        }
        else if (result.Remaining <= 0)
        {
            decimal over = -result.Remaining;
            result.Message = "Over budget by " + over.ToString("F2", CultureInfo.InvariantCulture) + " EUR";
        }

        return result;
    }

    // BR-10: 13.157 becomes 13.15
    public static decimal RoundDown(decimal amount)
    {
        return Math.Floor(amount * 100) / 100;
    }

    // BR-11: green below 75%, orange from 75% to 100%, red above 100%
    public static string GetStatus(decimal spent, decimal limit)
    {
        if (limit <= 0)
        {
            return spent > 0 ? "Over budget" : "On track";
        }

        decimal used = spent / limit;

        if (used > 1)
        {
            return "Over budget";
        }

        if (used >= 0.75m)
        {
            return "Careful";
        }

        return "On track";
    }

    // Monday to Sunday, but not past the end of the month
    public static int GetDaysLeftInWeek(DateTime today, int daysLeftInMonth)
    {
        int days;

        if (today.DayOfWeek == DayOfWeek.Sunday)
        {
            days = 1;
        }
        else
        {
            days = 8 - (int)today.DayOfWeek;
        }

        return Math.Min(days, daysLeftInMonth);
    }

    // BR-02: one-off only in its own month, repeating from start month until end month
    public static bool CountsInMonth(DateTime startMonth, DateTime? endMonth, bool isRepeating, DateTime month)
    {
        DateTime start = new DateTime(startMonth.Year, startMonth.Month, 1);
        DateTime current = new DateTime(month.Year, month.Month, 1);

        if (!isRepeating)
        {
            return start == current;
        }

        if (start > current)
        {
            return false;
        }

        return endMonth == null || endMonth.Value >= current;
    }
}