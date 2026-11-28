namespace QTKD.Domain.Entities;

/// <summary>Một dòng đơn giá dịch vụ thuộc một bảng giá.</summary>
public class PriceItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PriceListId { get; set; }

    public PriceList PriceList { get; set; } = null!;

    public string ServiceCode { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public string Currency { get; set; } = "VND";
}
