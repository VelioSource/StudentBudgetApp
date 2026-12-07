using Microsoft.AspNetCore.Mvc;
using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Services;

namespace StudentBudgetApp.Api.Controllers;

[ApiController]
[Route("api/incomes")]
public class IncomesController : ControllerBase
{
    private readonly IIncomeService _incomeService;

    public IncomesController(IIncomeService incomeService)
    {
        _incomeService = incomeService;
    }

    // GET /api/incomes?month=2026-10
    [HttpGet]
    public async Task<ActionResult<IncomeListResponse>> GetForMonth(string? month)
    {
        if (!MonthHelper.TryParse(month, out DateTime monthStart))
        {
            return Problem(statusCode: 400, title: "The month must look like 2026-10");
        }

        IncomeListResponse response = await _incomeService.GetForMonthAsync(User.GetUserId(), monthStart);

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<IncomeResponse>> Create(IncomeRequest request)
    {
        Dictionary<string, string> errors = _incomeService.Validate(request);

        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }

        IncomeResponse income = await _incomeService.CreateAsync(User.GetUserId(), request);

        return StatusCode(201, income);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<IncomeResponse>> Update(int id, IncomeRequest request)
    {
        Dictionary<string, string> errors = _incomeService.Validate(request);

        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }

        IncomeResponse? income = await _incomeService.UpdateAsync(User.GetUserId(), id, request);

        if (income == null)
        {
            return Problem(statusCode: 404, title: "Not found");
        }

        return Ok(income);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _incomeService.DeleteAsync(User.GetUserId(), id);

        if (!deleted)
        {
            return Problem(statusCode: 404, title: "Not found");
        }

        return NoContent();
    }

    private ActionResult ValidationErrors(Dictionary<string, string> errors)
    {
        foreach (KeyValuePair<string, string> error in errors)
        {
            ModelState.AddModelError(error.Key, error.Value);
        }

        return ValidationProblem(ModelState);
    }
}