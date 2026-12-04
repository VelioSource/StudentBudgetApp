using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace StudentBudgetApp.Core;

public static class BudgetValidator
{
    public const string AmountError = "Enter an amount above 0 and up to 10,000, with at most 2 decimal places.";

    // Accepts both 4.50 and 4,50
    public static bool TryParseAmount(string? text, out decimal amount)
    {
        amount = 0;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        text = text.Trim().Replace(',', '.');

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount))
        {
            return false;
        }

        int decimalPoint = text.IndexOf('.');

        if (decimalPoint >= 0 && text.Length - decimalPoint - 1 > 2)
        {
            return false;
        }

        return amount > 0 && amount <= 10000;
    }
    // BR-03: more than 0, at most 10,000.00 and at most 2 decimals
    public static bool IsValidAmount(decimal amount)
    {
        return amount > 0 && amount <= 10000 && decimal.Round(amount, 2) == amount;
    }
}