using Microsoft.EntityFrameworkCore;
using StudentBudgetApp.Api.Entities;

namespace StudentBudgetApp.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<FixedCost> FixedCosts => Set<FixedCost>();
    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Name).HasMaxLength(100).IsRequired();
            user.Property(u => u.Email).HasMaxLength(256).IsRequired();
            user.Property(u => u.PasswordHash).IsRequired();
            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Income>(income =>
        {
            income.Property(i => i.Source).HasMaxLength(100).IsRequired();
            income.Property(i => i.Amount).HasPrecision(10, 2);
            income.Property(i => i.StartMonth).HasColumnType("date");
            income.Property(i => i.EndMonth).HasColumnType("date");
            income.HasOne(i => i.User)
                .WithMany(u => u.Incomes)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FixedCost>(fixedCost =>
        {
            fixedCost.Property(f => f.Name).HasMaxLength(100).IsRequired();
            fixedCost.Property(f => f.Amount).HasPrecision(10, 2);
            fixedCost.Property(f => f.StartMonth).HasColumnType("date");
            fixedCost.Property(f => f.EndMonth).HasColumnType("date");
            fixedCost.HasOne(f => f.User)
                .WithMany(u => u.FixedCosts)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Expense>(expense =>
        {
            expense.Property(e => e.Amount).HasPrecision(10, 2);
            expense.Property(e => e.Date).HasColumnType("date");
            expense.Property(e => e.Note).HasMaxLength(100);
            expense.HasIndex(e => new { e.UserId, e.Date });
            expense.HasOne(e => e.User)
                .WithMany(u => u.Expenses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}