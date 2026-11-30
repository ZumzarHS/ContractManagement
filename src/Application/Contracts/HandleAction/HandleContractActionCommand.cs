using ContractManagement.Domain.Enums;

namespace Application.Contracts.HandleAction;

public sealed record HandleContractActionCommand(
    Guid ContractId,
    Guid EmployeeId,
    ContractAction Action);
