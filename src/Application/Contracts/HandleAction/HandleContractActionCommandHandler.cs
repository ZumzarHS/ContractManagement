using Application.Common.Results;
using Application.Contracts.Common;
using Application.Interfaces;
using ContractManagement.Domain.Entities;
using ContractManagement.Domain.Enums;

namespace Application.Contracts.HandleAction;

public sealed class HandleContractActionCommandHandler
{
    private readonly IContractRepository _contracts;
    private readonly IEmployeeRepository _employees;
    private readonly IDateProvider _dateProvider;

    public HandleContractActionCommandHandler(
        IContractRepository contracts,
        IEmployeeRepository employees,
        IDateProvider dateProvider)
    {
        _contracts = contracts;
        _employees = employees;
        _dateProvider = dateProvider;
    }

    public async Task<Result> Handle(
        HandleContractActionCommand command,
        CancellationToken ct)
    {
        if (command.Action == ContractAction.Renew)
        {
            return Result.Failure(new Error(
                "Contracts.RenewalRequiresCreation",
                "A renewal cannot be recorded without creating the renewed contract.",
                ErrorType.Validation));
        }

        if (command.Action is not (ContractAction.Terminate or ContractAction.DoNotRenew))
        {
            return Result.Failure(new Error(
                "Contracts.InvalidAction",
                "The selected contract action is not supported.",
                ErrorType.Validation));
        }

        if (await _employees.GetByIdAsync(command.EmployeeId, ct) is null)
        {
            return Result.Failure(
                ContractErrors.EmployeeNotFound(command.EmployeeId));
        }

        var contract = await _contracts.GetByIdAsync(command.ContractId, ct);
        if (contract is null)
            return Result.Failure(ContractErrors.NotFound(command.ContractId));

        var today = _dateProvider.Today;
        var oldValue = ContractSnapshot.Serialize(contract, today);
        try
        {
            switch (command.Action)
            {
                case ContractAction.Terminate:
                    contract.Terminate(today);
                    break;
                case ContractAction.DoNotRenew:
                    contract.DoNotRenew(today);
                    break;
            }
        }
        catch (InvalidOperationException)
        {
            return Result.Failure(new Error(
                "Contracts.ActionNotAvailable",
                "The contract action cannot be performed in its current state.",
                ErrorType.Validation));
        }

        var (historyAction, description) = command.Action switch
        {
            ContractAction.Terminate =>
                (HistoryActionType.ContractTerminated, "Contract terminated"),
            ContractAction.DoNotRenew =>
                (HistoryActionType.ContractNotRenewed, "Contract not renewed"),
            _ => throw new InvalidOperationException("Unsupported contract action.")
        };
        var history = ContractHistory.Create(
            contract.ContractId,
            command.EmployeeId,
            historyAction,
            description,
            oldValue,
            ContractSnapshot.Serialize(contract, today));
        contract.AddHistory(history);
        await _contracts.AddHistoryAsync(history, ct);
        await _contracts.SaveChangesAsync(ct);

        return Result.Success();
    }
}
