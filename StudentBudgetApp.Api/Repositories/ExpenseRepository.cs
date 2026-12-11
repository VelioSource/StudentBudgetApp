using Microsoft.EntityFrameworkCore;
using StudentBudgetApp.Api.Data;
using StudentBudgetApp.Api.Entities;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _db;

    public ExpenseRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Expense>> GetForMonthAsync(int userId, DateTime month, Category? category)
    {
        DateTime start = new DateTime(month.Year, month.Month, 1);
        DateTime end = start.AddMonths(1);

        IQueryable<Expense> query = _db.Expenses
            .Where(e => e.UserId == userId && e.Date >= start && e.Date < end);

        if (category != null)
        {
            query = query.Where(e => e.Category == category);
        }

        return await query
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .ToListAsync();
    }

    public async Task<Expense?> GetByIdAsync(int userId, int id)
    {
        return await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
    }
    // Adds a new expense to the database and saves the changes asynchronously.
    public async Task AddAsync(Expense expense)
    {
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Expense expense)
    {
        _db.Expenses.Remove(expense);
        await _db.SaveChangesAsync();
    }
}