using Microsoft.EntityFrameworkCore;
using StudentBudgetApp.Api.Data;
using StudentBudgetApp.Api.Entities;

namespace StudentBudgetApp.Api.Repositories;

public class FixedCostRepository : IFixedCostRepository
{
    private readonly AppDbContext _db;

    public FixedCostRepository(AppDbContext db)
    {
        _db = db;
    }

    // BR-02: one-off only in its own month, repeating from start month until end month
    public async Task<List<FixedCost>> GetForMonthAsync(int userId, DateTime month)
    {
        DateTime start = new DateTime(month.Year, month.Month, 1);

        return await _db.FixedCosts
            .Where(f => f.UserId == userId)
            .Where(f => (!f.IsRepeating && f.StartMonth == start) ||
                        (f.IsRepeating && f.StartMonth <= start && (f.EndMonth == null || f.EndMonth >= start)))
            .OrderBy(f => f.Id)
            .ToListAsync();
    }

    public async Task<FixedCost?> GetByIdAsync(int userId, int id)
    {
        return await _db.FixedCosts.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
    }

    public async Task AddAsync(FixedCost fixedCost)
    {
        _db.FixedCosts.Add(fixedCost);
        await _db.SaveChangesAsync();
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(FixedCost fixedCost)
    {
        _db.FixedCosts.Remove(fixedCost);
        await _db.SaveChangesAsync();
    }
}