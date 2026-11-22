using ContractManagement.Domain.Enums;
namespace Application.Contracts.Common;


public sealed record ContractResponse(
    Guid ContractId,
    string Title,
    string? Description,
    DateOnly StartDate,
    DateOnly? EndDate,
    DateOnly? ActionDate,
    bool IsActionDateManuallySet,
    int? NoticePeriodValue,
    NoticePeriodUnit? NoticePeriodUnit,
    ContractStatus ContractStatus,
    ActionStatus ActionStatus,
    Guid SupplierId,
    string SupplierName,
    IReadOnlyList<ContractLineResponse> ContractLines,
    string? LastHandledBy,
    DateTime? LastHandledAt
);
