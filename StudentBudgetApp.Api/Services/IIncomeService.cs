using StudentBudgetApp.Api.Dtos;

namespace StudentBudgetApp.Api.Services;

public interface IIncomeService
{
    // Returns an error message per field. Empty means the income is valid.
    Dictionary<string, string> Validate(IncomeRequest request);

    Task<IncomeListResponse> GetForMonthAsync(int userId, DateTime month);

    Task<IncomeResponse> CreateAsync(int userId, IncomeRequest request);

    // Returns null when the income does not exist (anymore) or belongs to someone else
    Task<IncomeResponse?> UpdateAsync(int userId, int id, IncomeRequest request);

    // Returns false when the income does not exist (anymore) or belongs to someone else
    Task<bool> DeleteAsync(int userId, int id);
}