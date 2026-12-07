using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Entities;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Repositories;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Services;

public class FixedCostService : IFixedCostService
{
    private readonly IFixedCostRepository _fixedCostRepository;

    public FixedCostService(IFixedCostRepository fixedCostRepository)
    {
        _fixedCostRepository = fixedCostRepository;
    }

    public Dictionary<string, string> Validate(FixedCostRequest request)
    {
        Dictionary<string, string> errors = new Dictionary<string, string>();

        if (!BudgetValidator.IsValidAmount(request.Amount!.Value))
        {
            errors["Amount"] = BudgetValidator.AmountError;
        }

        return errors;
    }

    public async Task<FixedCostListResponse> GetForMonthAsync(int userId, DateTime month)
    {
        List<FixedCost> fixedCosts = await _fixedCostRepository.GetForMonthAsync(userId, month);

        FixedCostListResponse response = new FixedCostListResponse();
        response.Total = fixedCosts.Sum(f => f.Amount);
        response.Items = fixedCosts.Select(ToResponse).ToList();

        return response;
    }

    public async Task<FixedCostResponse> CreateAsync(int userId, FixedCostRequest request)
    {
        FixedCost fixedCost = new FixedCost();
        fixedCost.UserId = userId;
        CopyValues(request, fixedCost);

        await _fixedCostRepository.AddAsync(fixedCost);

        return ToResponse(fixedCost);
    }

    public async Task<FixedCostResponse?> UpdateAsync(int userId, int id, FixedCostRequest request)
    {
        FixedCost? fixedCost = await _fixedCostRepository.GetByIdAsync(userId, id);
        DateTime thisMonth = MonthHelper.FirstOfMonth(BrusselsClock.Today);

        if (fixedCost == null || HasEnded(fixedCost, thisMonth))
        {
            return null;
        }

        // BR-13: a repeating fixed cost from an earlier month keeps its old amount in the earlier months.
        // The old row stops last month and a new row starts this month (Design 2.2).
        if (fixedCost.IsRepeating && fixedCost.StartMonth < thisMonth)
        {
            FixedCost newFixedCost = new FixedCost();
            newFixedCost.UserId = userId;
            CopyValues(request, newFixedCost);

            if (newFixedCost.StartMonth < thisMonth)
            {
                newFixedCost.StartMonth = thisMonth;
            }

            fixedCost.EndMonth = newFixedCost.StartMonth.AddMonths(-1);

            await _fixedCostRepository.AddAsync(newFixedCost);

            return ToResponse(newFixedCost);
        }

        CopyValues(request, fixedCost);
        await _fixedCostRepository.SaveAsync();

        return ToResponse(fixedCost);
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        FixedCost? fixedCost = await _fixedCostRepository.GetByIdAsync(userId, id);
        DateTime thisMonth = MonthHelper.FirstOfMonth(BrusselsClock.Today);

        if (fixedCost == null || HasEnded(fixedCost, thisMonth))
        {
            return false;
        }

        // BR-13: earlier months keep the fixed cost, it only stops counting from this month on
        if (fixedCost.IsRepeating && fixedCost.StartMonth < thisMonth)
        {
            fixedCost.EndMonth = thisMonth.AddMonths(-1);
            await _fixedCostRepository.SaveAsync();
        }
        else
        {
            await _fixedCostRepository.DeleteAsync(fixedCost);
        }

        return true;
    }

    // A fixed cost that already stopped before this month cannot be changed anymore
    private static bool HasEnded(FixedCost fixedCost, DateTime thisMonth)
    {
        return fixedCost.EndMonth != null && fixedCost.EndMonth < thisMonth;
    }

    private static void CopyValues(FixedCostRequest request, FixedCost fixedCost)
    {
        fixedCost.Name = request.Name.Trim();
        fixedCost.Amount = request.Amount!.Value;
        fixedCost.StartMonth = MonthHelper.FirstOfMonth(request.StartMonth!.Value);
        fixedCost.IsRepeating = request.IsRepeating;
    }

    private static FixedCostResponse ToResponse(FixedCost fixedCost)
    {
        return new FixedCostResponse
        {
            Id = fixedCost.Id,
            Name = fixedCost.Name,
            Amount = fixedCost.Amount,
            StartMonth = fixedCost.StartMonth,
            EndMonth = fixedCost.EndMonth,
            IsRepeating = fixedCost.IsRepeating
        };
    }
}