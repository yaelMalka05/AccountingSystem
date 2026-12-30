using AccountingSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountingSystem.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>().HasIndex(a => a.Number).IsUnique();
        modelBuilder.Entity<Account>().Property(a => a.Name).HasMaxLength(100);
    }
}