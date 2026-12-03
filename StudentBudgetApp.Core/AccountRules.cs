namespace StudentBudgetApp.Core;

public static class AccountRules
{
    // BR-16: at least 8 characters, at least 1 letter and 1 digit
    public const string PasswordPattern = @"^(?=.*[A-Za-z])(?=.*\d).{8,}$";

    public const string PasswordError = "The password needs at least 8 characters, with at least 1 letter and 1 digit.";
}
