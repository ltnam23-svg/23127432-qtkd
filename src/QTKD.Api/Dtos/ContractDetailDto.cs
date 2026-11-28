using QTKD.Domain.Enums;

namespace QTKD.Api.Dtos;

/// <summary>Chi tiết hợp đồng trả về cho GET /api/contracts/{id}.</summary>
public sealed record ContractDetailDto(
    Guid Id,
    string ContractNo,
    Guid CustomerId,
    string CustomerName,
    string? CustomerTaxCode,
    DateOnly StartDate,
    DateOnly EndDate,
    ContractStatus Status,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
