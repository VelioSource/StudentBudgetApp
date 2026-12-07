using System.ComponentModel.DataAnnotations;

namespace StudentBudgetApp.Api.Dtos;

public class FixedCostRequest
{
    [Required(ErrorMessage = "Enter a fixed-cost name.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public decimal? Amount { get; set; }

    [Required]
    public DateTime? StartMonth { get; set; }

    public bool IsRepeating { get; set; }
}