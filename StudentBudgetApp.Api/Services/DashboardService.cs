using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Entities;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Repositories;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly IIncomeRepository _incomeRepository;
    private readonly IFixedCostRepository _fixedCostRepository;
    private readonly IExpenseRepository _expenseRepository;

    public DashboardService(
        IIncomeRepository incomeRepository,
        IFixedCostRepository fixedCostRepository,
        IExpenseRepository expenseRepository)
    {
        _incomeRepository = incomeRepository;
        _fixedCostRepository = fixedCostRepository;
        _expenseRepository = expenseRepository;
    }

    // UC-05: take this month's income, fixed costs and expenses and calculate the numbers
    public async Task<DashboardResponse> GetAsync(int userId)
    {
        DateTime today = BrusselsClock.Today;
        DateTime thisMonth = MonthHelper.FirstOfMonth(today);

        List<Income> incomes = await _incomeRepository.GetForMonthAsync(userId, thisMonth);
        List<FixedCost> fixedCosts = await _fixedCostRepository.GetForMonthAsync(userId, thisMonth);
        List<Expense> expenses = await _expenseRepository.GetForMonthAsync(userId, thisMonth, null);

        decimal income = incomes.Sum(i => i.Amount);
        decimal fixedCost = fixedCosts.Sum(f => f.Amount);
        decimal spentBeforeToday = expenses.Where(e => e.Date < today).Sum(e => e.Amount);
        decimal spentToday = expenses.Where(e => e.Date == today).Sum(e => e.Amount);

        DashboardResponse response = new DashboardResponse();
        response.Budget = BudgetCalculator.Calculate(income, fixedCost, spentBeforeToday, spentToday, today);

        List<CategorySpendingResponse> categories = expenses
            .GroupBy(e => e.Category)
            .Select(group => new CategorySpendingResponse
            {
                Category = group.Key,
                Amount = group.Sum(e => e.Amount)
            })
            .OrderByDescending(c => c.Amount)
            .ToList();

        if (categories.Count > 0)
        {
            decimal highest = categories[0].Amount;

            foreach (CategorySpendingResponse category in categories)
            {
                category.BarProgress = (double)(category.Amount / highest);
            }
        }

        response.Categories = categories;

        return response;
    }
}
