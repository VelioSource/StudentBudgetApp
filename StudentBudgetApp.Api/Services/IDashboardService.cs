using StudentBudgetApp.Api.Dtos;

namespace StudentBudgetApp.Api.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetAsync(int userId);
}