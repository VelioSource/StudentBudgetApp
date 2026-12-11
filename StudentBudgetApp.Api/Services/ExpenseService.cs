using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Entities;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Repositories;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly ILogger<ExpenseService> _logger;

    public ExpenseService(IExpenseRepository expenseRepository, ILogger<ExpenseService> logger)
    {
        _expenseRepository = expenseRepository;
        _logger = logger;
    }

    public Dictionary<string, string> Validate(ExpenseRequest request)
    {
        Dictionary<string, string> errors = new Dictionary<string, string>();

        if (!BudgetValidator.IsValidAmount(request.Amount!.Value))
        {
            errors["Amount"] = BudgetValidator.AmountError;
        }

        if (request.Date!.Value.Date > BrusselsClock.Today)
        {
            errors["Date"] = "The date cannot be in the future.";
        }

        return errors;
    }

    public async Task<ExpenseListResponse> GetForMonthAsync(int userId, DateTime month, Category? category)
    {
        List<Expense> expenses = await _expenseRepository.GetForMonthAsync(userId, month, category);

        ExpenseListResponse response = new ExpenseListResponse();
        response.Total = expenses.Sum(e => e.Amount);

        response.PerCategory = expenses
            .GroupBy(e => e.Category)
            .Select(group => new CategoryTotalResponse
            {
                Category = group.Key,
                Amount = group.Sum(e => e.Amount)
            })
            .OrderByDescending(c => c.Amount)
            .ToList();

        response.Items = expenses.Select(ToResponse).ToList();

        return response;
    }

    public async Task<ExpenseResponse?> GetByIdAsync(int userId, int id)
    {
        Expense? expense = await _expenseRepository.GetByIdAsync(userId, id);

        if (expense == null)
        {
            return null;
        }

        return ToResponse(expense);
    }
    // Create a new expense for the specified user and return the created expense response.
    public async Task<ExpenseResponse> CreateAsync(int userId, ExpenseRequest request)
    {
        Expense expense = new Expense();
        expense.UserId = userId;
        CopyValues(request, expense);

        await _expenseRepository.AddAsync(expense);
        _logger.LogInformation("Expense {ExpenseId} created for user {UserId}", expense.Id, userId);

        return ToResponse(expense);
    }

    public async Task<ExpenseResponse?> UpdateAsync(int userId, int id, ExpenseRequest request)
    {
        Expense? expense = await _expenseRepository.GetByIdAsync(userId, id);

        if (expense == null)
        {
            return null;
        }

        CopyValues(request, expense);
        await _expenseRepository.SaveAsync();
        _logger.LogInformation("Expense {ExpenseId} updated for user {UserId}", expense.Id, userId);

        return ToResponse(expense);
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        Expense? expense = await _expenseRepository.GetByIdAsync(userId, id);

        if (expense == null)
        {
            return false;
        }

        await _expenseRepository.DeleteAsync(expense);
        _logger.LogInformation("Expense {ExpenseId} deleted for user {UserId}", expense.Id, userId);

        return true;
    }

    private static void CopyValues(ExpenseRequest request, Expense expense)
    {
        expense.Amount = request.Amount!.Value;
        expense.Category = request.Category!.Value;
        expense.Date = request.Date!.Value.Date;
        expense.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
    }

    private static ExpenseResponse ToResponse(Expense expense)
    {
        return new ExpenseResponse
        {
            Id = expense.Id,
            Amount = expense.Amount,
            Category = expense.Category,
            Date = expense.Date,
            Note = expense.Note
        };
    }
}