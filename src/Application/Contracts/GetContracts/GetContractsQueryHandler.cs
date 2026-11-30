using Application.Common.Results;
using Application.Contracts.Common;
using Application.Interfaces;

namespace Application.Contracts.GetContracts
{
    public class GetContractsQueryHandler
    {
        private readonly IContractRepository _contracts;
        private readonly IDateProvider _dateProvider;

        public GetContractsQueryHandler(
            IContractRepository contracts,
            IDateProvider dateProvider)
        {
            _contracts = contracts;
            _dateProvider = dateProvider;
        }
        public async Task<Result<IReadOnlyList<ContractListResponse>>> Handle(
            GetContractsQuery query,
            CancellationToken ct)
        {
            var contracts = await _contracts.GetAllAsync(ct);
            var today = _dateProvider.Today;

            var response = contracts
                .Select(contract => new ContractListResponse(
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
                    contract.Supplier.Name
                ))
                .ToList();

            return Result<IReadOnlyList<ContractListResponse>>.Success(response);
        }
    }
}
