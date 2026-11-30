using ContractManagement.Domain.Enums;

namespace Api.Contracts;

public sealed record HandleContractActionRequest(
    Guid EmployeeId,
    ContractAction Action);
