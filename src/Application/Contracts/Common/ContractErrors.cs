using Application.Common.Results;

namespace Application.Contracts.Common;

public static class ContractErrors
{
    public static Error NotFound(Guid contractId) =>
        new(
            "Contracts.NotFound",
            $"Contract with ID '{contractId}' was not found.",
            ErrorType.NotFound);
    public static Error EmployeeNotFound(Guid employeeId) =>
        new(
            "Employees.NotFound",
            $"Employee with ID '{employeeId}' was not found.",
            ErrorType.NotFound);
}