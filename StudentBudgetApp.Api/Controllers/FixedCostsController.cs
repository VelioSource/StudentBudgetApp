using Microsoft.AspNetCore.Mvc;
using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Services;

namespace StudentBudgetApp.Api.Controllers;

[ApiController]
[Route("api/fixed-costs")]
public class FixedCostsController : ControllerBase
{
    private readonly IFixedCostService _fixedCostService;

    public FixedCostsController(IFixedCostService fixedCostService)
    {
        _fixedCostService = fixedCostService;
    }

    // GET /api/fixed-costs?month=2026-10
    [HttpGet]
    public async Task<ActionResult<FixedCostListResponse>> GetForMonth(string? month)
    {
        if (!MonthHelper.TryParse(month, out DateTime monthStart))
        {
            return Problem(statusCode: 400, title: "The month must look like 2026-10");
        }

        FixedCostListResponse response = await _fixedCostService.GetForMonthAsync(User.GetUserId(), monthStart);

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<FixedCostResponse>> Create(FixedCostRequest request)
    {
        Dictionary<string, string> errors = _fixedCostService.Validate(request);

        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }

        FixedCostResponse fixedCost = await _fixedCostService.CreateAsync(User.GetUserId(), request);

        return StatusCode(201, fixedCost);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FixedCostResponse>> Update(int id, FixedCostRequest request)
    {
        Dictionary<string, string> errors = _fixedCostService.Validate(request);

        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }

        FixedCostResponse? fixedCost = await _fixedCostService.UpdateAsync(User.GetUserId(), id, request);

        if (fixedCost == null)
        {
            return Problem(statusCode: 404, title: "Not found");
        }

        return Ok(fixedCost);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _fixedCostService.DeleteAsync(User.GetUserId(), id);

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