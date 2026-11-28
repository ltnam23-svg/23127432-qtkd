using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Domain.Entities;
using QTKD.Domain.Enums;

namespace QTKD.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.TaxCode).HasMaxLength(50);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.Name);

        builder.HasData(
            new Customer
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Công ty TNHH Minh Phát",
                Status = CustomerStatus.Active,
                TaxCode = "0312345678",
                Email = "contact@minhphat.vn",
                Phone = "028 1234 5678",
                CreatedAt = new DateTime(2026, 1, 2, 8, 0, 0, DateTimeKind.Utc)
            },
            new Customer
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Công ty CP An Bình",
                Status = CustomerStatus.Active,
                TaxCode = "0309876543",
                Email = "info@anbinh.vn",
                Phone = "028 8765 4321",
                CreatedAt = new DateTime(2026, 1, 3, 8, 0, 0, DateTimeKind.Utc)
            });
    }
}
