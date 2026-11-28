namespace QTKD.Domain.Enums;

/// <summary>
/// Trạng thái hợp đồng theo sơ đồ trạng thái của Phase 1.
/// Tuần 05 chỉ cần trạng thái Draft; các trạng thái còn lại được khai báo sẵn
/// để tuần 06 bổ sung luồng gửi trình duyệt.
/// </summary>
public enum ContractStatus
{
    Draft = 0,
    PendingApproval = 1,
    RevisionRequested = 2,
    Approved = 3,
    Rejected = 4,
    Cancelled = 5
}
