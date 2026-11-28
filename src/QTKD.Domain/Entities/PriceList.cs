namespace QTKD.Domain.Entities;

/// <summary>Bảng giá dịch vụ áp dụng theo ngày hiệu lực.</summary>
public class PriceList
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public DateOnly EffectiveDate { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PriceItem> Items { get; set; } = new List<PriceItem>();
}
