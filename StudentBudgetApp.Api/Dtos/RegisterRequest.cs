using System.ComponentModel.DataAnnotations;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Dtos;

public class RegisterRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(AccountRules.PasswordPattern, ErrorMessage = AccountRules.PasswordError)]
    public string Password { get; set; } = string.Empty;
}