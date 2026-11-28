using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Domain.Entities;

namespace QTKD.Infrastructure.Persistence.Configurations;

public class PriceItemConfiguration : IEntityTypeConfiguration<PriceItem>
{
    public void Configure(EntityTypeBuilder<PriceItem> builder)
    {
        builder.ToTable("PriceItems", table =>
            table.HasCheckConstraint("CK_PriceItems_UnitPrice", "\"UnitPrice\" > 0"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ServiceCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Description).HasMaxLength(500);

        builder.Property(x => x.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Currency)
            .HasMaxLength(3)
            .IsRequired()
            .HasDefaultValue("VND");

        builder.HasIndex(x => new { x.PriceListId, x.ServiceCode }).IsUnique();

        builder.HasData(
            new PriceItem
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                PriceListId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ServiceCode = "SVC-001",
                Description = "Tư vấn triển khai hệ thống",
                UnitPrice = 1_500_000m,
                Currency = "VND"
            },
            new PriceItem
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                PriceListId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ServiceCode = "SVC-002",
                Description = "Bảo trì hệ thống hằng tháng",
                UnitPrice = 2_750_000m,
                Currency = "VND"
            });
    }
}
