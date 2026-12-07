using Microsoft.AspNetCore.Mvc;
using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Services;

namespace StudentBudgetApp.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> Get()
    {
        DashboardResponse response = await _dashboardService.GetAsync(User.GetUserId());

        return Ok(response);
    }
}