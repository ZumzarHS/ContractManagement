using Application.Common.Results;
using Application.Contracts.Common;
using Application.Interfaces;

namespace Application.Contracts.GetContractById;

public class GetContractByIdQueryHandler
{
    private readonly IContractRepository _contracts;
    private readonly IDateProvider _dateProvider;

    public GetContractByIdQueryHandler(
        IContractRepository contracts,
        IDateProvider dateProvider)
    {
        _contracts = contracts;
        _dateProvider = dateProvider;
    }

    public async Task<Result<ContractResponse>> Handle(
        GetContractByIdQuery query,
        CancellationToken ct)
    {
        var contract = await _contracts.GetByIdAsync(query.ContractId, ct);

        if (contract is null)
        {
            return Result<ContractResponse>.Failure(
                ContractErrors.NotFound(query.ContractId));
        }

        var today = _dateProvider.Today;
        var latestHistory = contract.History
            .OrderByDescending(h => h.Timestamp)
            .FirstOrDefault();

        var response = new ContractResponse(
            contract.ContractId,
            contract.Title,
            contract.Description,
            contract.StartDate,
            contract.EndDate,
            contract.ActionDate,
            contract.IsActionDateManuallySet,
            contract.NoticePeriodValue,
            contract.NoticePeriodUnit,
            contract.GetContractStatus(today),
            contract.GetActionStatus(today),
            contract.SupplierId,
            contract.Supplier.Name,
            contract.ContractLines.Select(cl => new ContractLineResponse(
                cl.ContractLineId,
                cl.CatalogItemId,
                cl.CatalogItem.Name,
                cl.Producer,
                cl.Model,
                cl.Price,
                cl.Quantity,
                cl.Description,
                cl.InitialAmount,
                cl.DeliveryFrequencyInterval,
                cl.DeliveryFrequencyUnit,
                cl.PaymentFrequencyInterval,
                cl.PaymentFrequencyUnit
            )).ToList(),
            latestHistory?.Employee.Name,
            latestHistory?.Timestamp
        );

        return Result<ContractResponse>.Success(response);
    }
}