using ContractManagement.Domain.Enums;

namespace ContractManagement.Domain.Entities
{
    public class Contract
    {
        public Guid ContractId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly? EndDate { get; private set; }
        public DateOnly? ActionDate { get; private set; }
        public bool IsActionDateManuallySet { get; private set; }
        public int? NoticePeriodValue { get; private set; }
        public NoticePeriodUnit? NoticePeriodUnit { get; private set; }
        public ContractStatus ContractStatus { get; private set; }
        public ActionStatus ActionStatus { get; private set; }
        public Guid SupplierId { get; private set; }
        public Supplier Supplier { get; private set; } = null!;
        public Guid? PreviousContractId { get; private set; }
        public Contract? PreviousContract { get; private set; }

        private readonly List<ContractLine> _contractLines = new();
        private readonly List<ContractHistory> _history = new();

        public IReadOnlyCollection<ContractLine> ContractLines => _contractLines.AsReadOnly();
        public IReadOnlyCollection<ContractHistory> History => _history.AsReadOnly();

        // EF Core kan bruge denne constructor til at indlæse entiteter.
        private Contract() { }

        public static Contract Create(
            Guid supplierId,
            string title,
            string? description,
            DateOnly startDate,
            DateOnly? endDate,
            DateOnly? actionDate,
            int? noticePeriodValue,
            NoticePeriodUnit? noticePeriodUnit,
            DateOnly today)
        {
            ValidateDetails(
                supplierId,
                title,
                startDate,
                endDate,
                noticePeriodValue);

            var contract = new Contract
            {
                ContractId = Guid.NewGuid(),
                SupplierId = supplierId,
                Title = title,
                Description = description,
                StartDate = startDate,
                EndDate = endDate,
                ActionDate = actionDate,
                NoticePeriodValue = noticePeriodValue,
                NoticePeriodUnit = noticePeriodUnit,
                ContractStatus = startDate > today
                    ? ContractStatus.Pending
                    : ContractStatus.Active,
                ActionStatus = ActionStatus.None,
                IsActionDateManuallySet = actionDate.HasValue
            };

            if (!actionDate.HasValue)
                contract.RecalculateActionDate();

            return contract;
        }

        public void UpdateDetails(
            Guid supplierId,
            string title,
            string? description,
            DateOnly startDate,
            DateOnly? endDate,
            DateOnly? actionDate,
            int? noticePeriodValue,
            NoticePeriodUnit? noticePeriodUnit,
            bool actionDateChanged,
            DateOnly today)
        {
            EnsureEditable(today);

            ValidateDetails(
                supplierId,
                title,
                startDate,
                endDate,
                noticePeriodValue);

            var currentStatus = GetContractStatus(today);

            if (currentStatus == ContractStatus.Active && startDate != StartDate)
                throw new InvalidOperationException(
                    "The start date of an active contract cannot be changed.");

            SupplierId = supplierId;
            Title = title;
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            NoticePeriodValue = noticePeriodValue;
            NoticePeriodUnit = noticePeriodUnit;

            if (actionDateChanged)
            {
                if (actionDate.HasValue)
                    SetActionDateManually(actionDate.Value, today);
                else
                    ClearManualActionDate(today);
            }
            else if (!IsActionDateManuallySet)
            {
                RecalculateActionDate();
            }
        }

        public ContractStatus GetContractStatus(DateOnly today)
        {
            if (ContractStatus == ContractStatus.Terminated)
                return ContractStatus.Terminated;

            if (today < StartDate)
                return ContractStatus.Pending;

            if (EndDate.HasValue && today > EndDate.Value)
                return ContractStatus.Completed;

            return ContractStatus.Active;
        }

        public ActionStatus GetActionStatus(DateOnly today)
        {
            if (ActionStatus == ActionStatus.ActionHandled)
                return ActionStatus.ActionHandled;

            if (!ActionDate.HasValue)
                return ActionStatus.None;

            if (ActionDate.Value <= today)
                return ActionStatus.RequiresAction;

            return ActionDate.Value <= today.AddDays(30)
                ? ActionStatus.Upcoming
                : ActionStatus.None;
        }

        public void Terminate(DateOnly today)
        {
            EnsureActionAvailable(today, allowCompleted: false);
            ContractStatus = ContractStatus.Terminated;
            ActionStatus = ActionStatus.ActionHandled;
        }

        public void DoNotRenew(DateOnly today)
        {
            EnsureActionAvailable(today, allowCompleted: true);
            ActionStatus = ActionStatus.ActionHandled;
        }

        public void SetActionDateManually(DateOnly actionDate, DateOnly today)
        {
            EnsureEditable(today);

            ActionDate = actionDate;
            IsActionDateManuallySet = true;
        }

        public void ClearManualActionDate(DateOnly today)
        {
            EnsureEditable(today);

            IsActionDateManuallySet = false;
            RecalculateActionDate();
        }

        private void RecalculateActionDate()
        {
            if (!EndDate.HasValue ||
                !NoticePeriodValue.HasValue ||
                !NoticePeriodUnit.HasValue)
            {
                ActionDate = null;
                return;
            }

            var unit = NoticePeriodUnit.Value;
            ActionDate = unit switch
            {
                Enums.NoticePeriodUnit.Days => EndDate.Value.AddDays(-NoticePeriodValue.Value),
                Enums.NoticePeriodUnit.Months => EndDate.Value.AddMonths(-NoticePeriodValue.Value),
                Enums.NoticePeriodUnit.Years => EndDate.Value.AddYears(-NoticePeriodValue.Value),
                _ => null
            };
        }

        public void AddLine(ContractLine line, DateOnly today)
        {
            EnsureEditable(today);
            ArgumentNullException.ThrowIfNull(line);

            if (_contractLines.Contains(line))
                throw new InvalidOperationException(
                    "Contract line already belongs to this contract.");

            line.SetContract(this);
            _contractLines.Add(line);
        }

        public void RemoveLine(ContractLine line, DateOnly today)
        {
            EnsureEditable(today);
            ArgumentNullException.ThrowIfNull(line);

            if (!_contractLines.Remove(line))
                throw new InvalidOperationException(
                    "Contract line does not belong to this contract.");
        }

        public void UpdateLine(
            ContractLine line,
            Guid catalogItemId,
            string? producer,
            string? model,
            decimal price,
            int? quantity,
            string? description,
            decimal? initialAmount,
            int? deliveryFrequencyInterval,
            FrequencyUnit? deliveryFrequencyUnit,
            int paymentFrequencyInterval,
            FrequencyUnit paymentFrequencyUnit,
            DateOnly today)
        {
            EnsureEditable(today);

            ArgumentNullException.ThrowIfNull(line);

            if (!_contractLines.Contains(line))
                throw new InvalidOperationException(
                    "Contract line does not belong to this contract.");

            line.UpdateDetails(
                catalogItemId,
                producer,
                model,
                price,
                quantity,
                description,
                initialAmount,
                deliveryFrequencyInterval,
                deliveryFrequencyUnit,
                paymentFrequencyInterval,
                paymentFrequencyUnit);
        }

        private void EnsureEditable(DateOnly today)
        {
            var status = GetContractStatus(today);

            if (status is ContractStatus.Completed or ContractStatus.Terminated)
                throw new InvalidOperationException(
                    "Completed or terminated contracts cannot be edited.");
        }

        private void EnsureActionAvailable(DateOnly today, bool allowCompleted)
        {
            var contractStatus = GetContractStatus(today);
            var actionStatus = GetActionStatus(today);
            var hasAvailableAction =
                actionStatus is ActionStatus.Upcoming or ActionStatus.RequiresAction;
            var isOpenContract =
                contractStatus is ContractStatus.Pending or ContractStatus.Active;
            var isEligibleCompletedContract =
                allowCompleted &&
                contractStatus == ContractStatus.Completed &&
                actionStatus == ActionStatus.RequiresAction;

            if (contractStatus == ContractStatus.Terminated ||
                !hasAvailableAction ||
                (!isOpenContract && !isEligibleCompletedContract))
            {
                throw new InvalidOperationException(
                    "The contract action cannot be performed in its current state.");
            }
        }

        public void AddHistory(ContractHistory history)
        {
            ArgumentNullException.ThrowIfNull(history);
            _history.Add(history);
        }

        private static void ValidateDetails(
            Guid supplierId,
            string title,
            DateOnly startDate,
            DateOnly? endDate,
            int? noticePeriodValue)
        {
            if (supplierId == Guid.Empty)
                throw new ArgumentException("SupplierId is required.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.");

            if (endDate.HasValue && endDate.Value < startDate)
                throw new ArgumentException(
                    "End date cannot be before start date.");

            if (noticePeriodValue.HasValue && noticePeriodValue.Value < 0)
                throw new ArgumentException(
                    "Notice period value cannot be negative.");
        }
    }
}
