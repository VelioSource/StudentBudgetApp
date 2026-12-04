using System.ComponentModel.DataAnnotations;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Dtos;

public class ExpenseRequest
{
    [Required]
    public decimal? Amount { get; set; }

    [Required(ErrorMessage = "Choose a category.")]
    [EnumDataType(typeof(Category))]
    public Category? Category { get; set; }

    [Required]
    public DateTime? Date { get; set; }

    [MaxLength(100)]
    public string? Note { get; set; }
}