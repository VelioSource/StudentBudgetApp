using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Entities;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Repositories;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Services;

public class IncomeService : IIncomeService
{
    private readonly IIncomeRepository _incomeRepository;

    public IncomeService(IIncomeRepository incomeRepository)
    {
        _incomeRepository = incomeRepository;
    }

    public Dictionary<string, string> Validate(IncomeRequest request)
    {
        Dictionary<string, string> errors = new Dictionary<string, string>();

        if (!BudgetValidator.IsValidAmount(request.Amount!.Value))
        {
            errors["Amount"] = BudgetValidator.AmountError;
        }

        return errors;
    }

    public async Task<IncomeListResponse> GetForMonthAsync(int userId, DateTime month)
    {
        List<Income> incomes = await _incomeRepository.GetForMonthAsync(userId, month);

        IncomeListResponse response = new IncomeListResponse();
        response.Total = incomes.Sum(i => i.Amount);
        response.Items = incomes.Select(ToResponse).ToList();

        return response;
    }

    public async Task<IncomeResponse> CreateAsync(int userId, IncomeRequest request)
    {
        Income income = new Income();
        income.UserId = userId;
        CopyValues(request, income);

        await _incomeRepository.AddAsync(income);

        return ToResponse(income);
    }

    public async Task<IncomeResponse?> UpdateAsync(int userId, int id, IncomeRequest request)
    {
        Income? income = await _incomeRepository.GetByIdAsync(userId, id);
        DateTime thisMonth = MonthHelper.FirstOfMonth(BrusselsClock.Today);

        if (income == null || HasEnded(income, thisMonth))
        {
            return null;
        }

        // BR-13: a repeating income from an earlier month keeps its old amount in the earlier months.
        // The old row stops last month and a new row starts this month (Design 2.2).
        if (income.IsRepeating && income.StartMonth < thisMonth)
        {
            Income newIncome = new Income();
            newIncome.UserId = userId;
            CopyValues(request, newIncome);

            if (newIncome.StartMonth < thisMonth)
            {
                newIncome.StartMonth = thisMonth;
            }

            income.EndMonth = newIncome.StartMonth.AddMonths(-1);

            await _incomeRepository.AddAsync(newIncome);

            return ToResponse(newIncome);
        }

        CopyValues(request, income);
        await _incomeRepository.SaveAsync();

        return ToResponse(income);
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        Income? income = await _incomeRepository.GetByIdAsync(userId, id);
        DateTime thisMonth = MonthHelper.FirstOfMonth(BrusselsClock.Today);

        if (income == null || HasEnded(income, thisMonth))
        {
            return false;
        }

        // BR-13: earlier months keep the income, it only stops counting from this month on
        if (income.IsRepeating && income.StartMonth < thisMonth)
        {
            income.EndMonth = thisMonth.AddMonths(-1);
            await _incomeRepository.SaveAsync();
        }
        else
        {
            await _incomeRepository.DeleteAsync(income);
        }

        return true;
    }

    // An income that already stopped before this month cannot be changed anymore
    private static bool HasEnded(Income income, DateTime thisMonth)
    {
        return income.EndMonth != null && income.EndMonth < thisMonth;
    }

    private static void CopyValues(IncomeRequest request, Income income)
    {
        income.Source = request.Source.Trim();
        income.Amount = request.Amount!.Value;
        income.StartMonth = MonthHelper.FirstOfMonth(request.StartMonth!.Value);
        income.IsRepeating = request.IsRepeating;
    }

    private static IncomeResponse ToResponse(Income income)
    {
        return new IncomeResponse
        {
            Id = income.Id,
            Source = income.Source,
            Amount = income.Amount,
            StartMonth = income.StartMonth,
            EndMonth = income.EndMonth,
            IsRepeating = income.IsRepeating
        };
    }
}