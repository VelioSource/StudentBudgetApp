using Microsoft.EntityFrameworkCore;
using StudentBudgetApp.Api.Data;
using StudentBudgetApp.Api.Entities;

namespace StudentBudgetApp.Api.Repositories;

public class IncomeRepository : IIncomeRepository
{
    private readonly AppDbContext _db;

    public IncomeRepository(AppDbContext db)
    {
        _db = db;
    }

    // BR-02: one-off only in its own month, repeating from start month until end month
    public async Task<List<Income>> GetForMonthAsync(int userId, DateTime month)
    {
        DateTime start = new DateTime(month.Year, month.Month, 1);

        return await _db.Incomes
            .Where(i => i.UserId == userId)
            .Where(i => (!i.IsRepeating && i.StartMonth == start) ||
                        (i.IsRepeating && i.StartMonth <= start && (i.EndMonth == null || i.EndMonth >= start)))
            .OrderBy(i => i.Id)
            .ToListAsync();
    }

    public async Task<Income?> GetByIdAsync(int userId, int id)
    {
        return await _db.Incomes.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);
    }

    public async Task AddAsync(Income income)
    {
        _db.Incomes.Add(income);
        await _db.SaveChangesAsync();
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Income income)
    {
        _db.Incomes.Remove(income);
        await _db.SaveChangesAsync();
    }
}