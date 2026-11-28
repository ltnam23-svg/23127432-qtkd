using QTKD.Domain.Enums;

namespace QTKD.Domain.Entities;

/// <summary>Khách hàng doanh nghiệp sử dụng dịch vụ của công ty.</summary>
public class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public CustomerStatus Status { get; set; } = CustomerStatus.Active;

    public string? TaxCode { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
