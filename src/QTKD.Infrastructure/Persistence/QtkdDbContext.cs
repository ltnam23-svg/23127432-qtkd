using Microsoft.EntityFrameworkCore;
using QTKD.Domain.Entities;

namespace QTKD.Infrastructure.Persistence;

/// <summary>
/// DbContext trung tâm của hệ thống QTKD.
/// Cấu hình chi tiết của từng bảng nằm trong thư mục Persistence/Configurations.
/// </summary>
public class QtkdDbContext : DbContext
{
    public QtkdDbContext(DbContextOptions<QtkdDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Contract> Contracts => Set<Contract>();

    public DbSet<PriceList> PriceLists => Set<PriceList>();

    public DbSet<PriceItem> PriceItems => Set<PriceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(QtkdDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
