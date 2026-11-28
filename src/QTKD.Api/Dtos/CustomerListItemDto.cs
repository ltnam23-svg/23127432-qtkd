using QTKD.Domain.Enums;

namespace QTKD.Api.Dtos;

/// <summary>Dòng khách hàng trả về cho GET /api/customers.</summary>
public sealed record CustomerListItemDto(
    Guid Id,
    string Name,
    CustomerStatus Status,
    string? TaxCode,
    string? Email,
    string? Phone,
    int ContractCount);
