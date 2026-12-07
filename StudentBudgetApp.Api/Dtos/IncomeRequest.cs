using System.ComponentModel.DataAnnotations;

namespace StudentBudgetApp.Api.Dtos;

public class IncomeRequest
{
    [Required(ErrorMessage = "Enter an income source.")]
    [MaxLength(100)]
    public string Source { get; set; } = string.Empty;

    [Required]
    public decimal? Amount { get; set; }

    [Required]
    public DateTime? StartMonth { get; set; }

    public bool IsRepeating { get; set; }
}