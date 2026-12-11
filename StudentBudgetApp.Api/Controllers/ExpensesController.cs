using Microsoft.AspNetCore.Mvc;
using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Helpers;
using StudentBudgetApp.Api.Services;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Controllers;
//turns this class into a controller that can handle HTTP requests and responses.
[ApiController]
[Route("api/expenses")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    // GET /api/expenses?month=2026-10&category=Leisure
    [HttpGet]
    public async Task<ActionResult<ExpenseListResponse>> GetForMonth(string? month, Category? category)
    {
        if (!MonthHelper.TryParse(month, out DateTime monthStart))
        {
            return Problem(statusCode: 400, title: "The month must look like 2026-10");
        }

        ExpenseListResponse response = await _expenseService.GetForMonthAsync(User.GetUserId(), monthStart, category);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExpenseResponse>> GetById(int id)
    {
        ExpenseResponse? expense = await _expenseService.GetByIdAsync(User.GetUserId(), id);

        if (expense == null)
        {
            return Problem(statusCode: 404, title: "This expense no longer exists");
        }

        return Ok(expense);
    }
    // POST /api/expenses 
    //httppost indicates that this method will handle http post requests.
    [HttpPost]
    public async Task<ActionResult<ExpenseResponse>> Create(ExpenseRequest request)
    {
        Dictionary<string, string> errors = _expenseService.Validate(request);

        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }
        // Create the expense and return a 201 Created response with the location of the new resource.
        ExpenseResponse expense = await _expenseService.CreateAsync(User.GetUserId(), request);
       
        return CreatedAtAction(nameof(GetById), new { id = expense.Id }, expense);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ExpenseResponse>> Update(int id, ExpenseRequest request)
    {
        Dictionary<string, string> errors = _expenseService.Validate(request);

        if (errors.Count > 0)
        {
            return ValidationErrors(errors);
        }

        ExpenseResponse? expense = await _expenseService.UpdateAsync(User.GetUserId(), id, request);

        if (expense == null)
        {
            return Problem(statusCode: 404, title: "This expense no longer exists");
        }

        return Ok(expense);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _expenseService.DeleteAsync(User.GetUserId(), id);

        if (!deleted)
        {
            return Problem(statusCode: 404, title: "This expense no longer exists");
        }

        return NoContent();
    }

    // Same 400 format as the automatic validation: a message per field (Design 3.1)
    private ActionResult ValidationErrors(Dictionary<string, string> errors)
    {
        foreach (KeyValuePair<string, string> error in errors)
        {
            ModelState.AddModelError(error.Key, error.Value);
        }

        return ValidationProblem(ModelState);
    }
}