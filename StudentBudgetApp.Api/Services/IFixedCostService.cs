using StudentBudgetApp.Api.Dtos;

namespace StudentBudgetApp.Api.Services;

public interface IFixedCostService
{
    // Returns an error message per field. Empty means the fixed cost is valid.
    Dictionary<string, string> Validate(FixedCostRequest request);

    Task<FixedCostListResponse> GetForMonthAsync(int userId, DateTime month);

    Task<FixedCostResponse> CreateAsync(int userId, FixedCostRequest request);

    // Returns null when the fixed cost does not exist (anymore) or belongs to someone else
    Task<FixedCostResponse?> UpdateAsync(int userId, int id, FixedCostRequest request);

    // Returns false when the fixed cost does not exist (anymore) or belongs to someone else
    Task<bool> DeleteAsync(int userId, int id);
}