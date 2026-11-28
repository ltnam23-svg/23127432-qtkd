using QTKD.Domain.Enums;

namespace QTKD.Domain.Entities;

/// <summary>Hợp đồng dịch vụ giữa công ty và khách hàng.</summary>
public class Contract
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string ContractNo { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
