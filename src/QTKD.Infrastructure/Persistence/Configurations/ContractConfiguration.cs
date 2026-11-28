using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Domain.Entities;
using QTKD.Domain.Enums;

namespace QTKD.Infrastructure.Persistence.Configurations;

public class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.ToTable("Contracts", table =>
            table.HasCheckConstraint("CK_Contracts_DateRange", "\"EndDate\" >= \"StartDate\""));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ContractNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.ContractNo).IsUnique();

        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Contracts)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CustomerId);

        builder.HasData(
            new Contract
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                ContractNo = "HD-2026-018",
                CustomerId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                StartDate = new DateOnly(2026, 1, 1),
                EndDate = new DateOnly(2026, 12, 31),
                Status = ContractStatus.Draft,
                Notes = "Hợp đồng dịch vụ tư vấn và bảo trì hệ thống năm 2026.",
                CreatedAt = new DateTime(2026, 1, 5, 9, 30, 0, DateTimeKind.Utc)
            });
    }
}
