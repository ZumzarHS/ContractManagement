using ContractManagement.Domain.Entities;
using ContractManagement.Domain.Enums;

namespace Tests.Domain;

public class ContractTests
{
    [Fact]
    public void Create_EndDateBeforeStartDate_ThrowsArgumentException()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        var startDate = new DateOnly(2027, 5, 1);
        var endDate = new DateOnly(2027, 4, 1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Contract.Create(
                supplierId,
                "Testkontrakt",
                null,
                startDate,
                endDate,
                null,
                null,
                null,
                new DateOnly(2026, 1, 1)));
    }
    [Fact]
    public void Create_NoTitle_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Contract.Create(
                Guid.NewGuid(),
                string.Empty,
                null,
                new DateOnly(2027, 4, 1),
                new DateOnly(2027, 5, 1),
                null,
                null,
                null,
                new DateOnly(2026, 1, 1)));
    }
    [Fact]
    public void Create_EmptySupplierId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Contract.Create(
                Guid.Empty,
                "Testkontrakt",
                null,
                new DateOnly(2027, 4, 1),
                new DateOnly(2027, 5, 1),
                null,
                null,
                null,
                new DateOnly(2026, 1, 1)));
    }
    [Fact]
    public void Create_ValidInput_CreatesContract()
    {
        var supplierId = Guid.NewGuid();
        var startDate = new DateOnly(2027, 4, 1);
        var endDate = new DateOnly(2027, 5, 1);

        var contract = Contract.Create(
            supplierId,
            "Testkontrakt",
            null,
            startDate,
            endDate,
            null,
            null,
            null,
            new DateOnly(2026, 1, 1));

        Assert.NotEqual(Guid.Empty, contract.ContractId);
        Assert.Equal(supplierId, contract.SupplierId);
        Assert.Equal("Testkontrakt", contract.Title);
        Assert.Equal(startDate, contract.StartDate);
        Assert.Equal(endDate, contract.EndDate);
    }

    [Theory]
    [InlineData(30, NoticePeriodUnit.Days, 2027, 3, 2)]
    [InlineData(3, NoticePeriodUnit.Months, 2027, 1, 1)]
    [InlineData(1, NoticePeriodUnit.Years, 2026, 4, 1)]
    public void Create_AutomaticallyCalculatesActionDate(
        int periodValue,
        NoticePeriodUnit unit,
        int expectedYear,
        int expectedMonth,
        int expectedDay)
    {
        var contract = Contract.Create(
            Guid.NewGuid(),
            "Testkontrakt",
            null,
            new DateOnly(2026, 1, 1),
            new DateOnly(2027, 4, 1),
            null,
            periodValue,
            unit,
            new DateOnly(2026, 1, 1));

        Assert.Equal(
            new DateOnly(expectedYear, expectedMonth, expectedDay),
            contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Create_ZeroNoticePeriodUsesEndDate()
    {
        var endDate = new DateOnly(2027, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), endDate,
            null, 0, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));

        Assert.Equal(endDate, contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Create_MissingActionDateDataLeavesActionDateNull()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), null,
            null, null, null,
            new DateOnly(2026, 1, 1));

        Assert.Null(contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Create_MissingNoticePeriodPartLeavesActionDateNull()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, null, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));

        Assert.Null(contract.ActionDate);
    }

    [Fact]
    public void Create_ManualActionDateIsMarkedManual()
    {
        var manualDate = new DateOnly(2026, 12, 15);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            manualDate, 3, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));

        Assert.Equal(manualDate, contract.ActionDate);
        Assert.True(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Update_AutomaticActionDateRecalculatesForEndDateAndNoticePeriod()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, 3, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 8, 31),
            contract.ActionDate, 6, NoticePeriodUnit.Months,
            actionDateChanged: false,
            today: new DateOnly(2026, 1, 1));

        Assert.Equal(new DateOnly(2027, 2, 28), contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Update_ManualActionDateIsPreservedAcrossRelevantChanges()
    {
        var manualDate = new DateOnly(2026, 12, 15);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            manualDate, 3, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2028, 6, 1),
            manualDate, 12, NoticePeriodUnit.Months,
            actionDateChanged: false,
            today: new DateOnly(2026, 1, 1));

        Assert.Equal(manualDate, contract.ActionDate);
        Assert.True(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Update_CanOverrideAutomaticDateManually()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, 3, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));
        var manualDate = new DateOnly(2026, 11, 20);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            manualDate, 3, NoticePeriodUnit.Months,
            actionDateChanged: true,
            today: new DateOnly(2026, 1, 1));

        Assert.Equal(manualDate, contract.ActionDate);
        Assert.True(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Update_ClearingManualDateRestoresAutomaticCalculation()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            new DateOnly(2026, 11, 20), 3, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, 3, NoticePeriodUnit.Months,
            actionDateChanged: true,
            today: new DateOnly(2026, 1, 1));

        Assert.Equal(new DateOnly(2027, 1, 1), contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Create_ActionDateMayBeBeforeStartDate()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2027, 6, 1), new DateOnly(2027, 12, 31),
            null, 1, NoticePeriodUnit.Years,
            new DateOnly(2026, 1, 1));

        Assert.Equal(new DateOnly(2026, 12, 31), contract.ActionDate);
    }

    [Theory]
    [InlineData(2027, 3, 31, 1, 2027, 2, 28)]
    [InlineData(2027, 12, 31, 1, 2027, 11, 30)]
    [InlineData(2028, 2, 29, 1, 2028, 1, 29)]
    public void Create_MonthCalculationUsesDateOnlyMonthLengthHandling(
        int endYear,
        int endMonth,
        int endDay,
        int period,
        int expectedYear,
        int expectedMonth,
        int expectedDay)
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1),
            new DateOnly(endYear, endMonth, endDay),
            null, period, NoticePeriodUnit.Months,
            new DateOnly(2026, 1, 1));

        Assert.Equal(
            new DateOnly(expectedYear, expectedMonth, expectedDay),
            contract.ActionDate);
    }

    [Theory]
    [InlineData(-1, ActionStatus.RequiresAction)]
    [InlineData(0, ActionStatus.RequiresAction)]
    [InlineData(1, ActionStatus.Upcoming)]
    [InlineData(30, ActionStatus.Upcoming)]
    [InlineData(31, ActionStatus.None)]
    public void GetActionStatus_UsesTodayAndThirtyDayWindow(
        int daysFromToday,
        ActionStatus expectedStatus)
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(daysFromToday), null, null,
            today);

        Assert.Equal(expectedStatus, contract.GetActionStatus(today));
    }

    [Fact]
    public void GetActionStatus_NoActionDateReturnsNone()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), null, null, null, null,
            new DateOnly(2026, 4, 1));

        Assert.Equal(
            ActionStatus.None,
            contract.GetActionStatus(new DateOnly(2026, 4, 1)));
    }

    [Fact]
    public void DoNotRenew_RemainsHandledAfterActionDatePasses()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(10), null, null,
            today);

        contract.DoNotRenew(today);

        Assert.Equal(
            ActionStatus.ActionHandled,
            contract.GetActionStatus(today.AddDays(100)));
    }

    [Fact]
    public void DoNotRenew_RejectsActionOutsideUpcomingWindow()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(31), null, null,
            today);

        Assert.Throws<InvalidOperationException>(() => contract.DoNotRenew(today));
        Assert.Equal(ActionStatus.None, contract.ActionStatus);
    }

    [Fact]
    public void Terminate_SetsContractAndActionStatus()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(10), null, null,
            today);

        contract.Terminate(today);

        Assert.Equal(ContractStatus.Terminated, contract.GetContractStatus(today));
        Assert.Equal(ActionStatus.ActionHandled, contract.GetActionStatus(today));
    }

    [Fact]
    public void DoNotRenew_LeavesContractStatusToDynamicEndDateCalculation()
    {
        var today = new DateOnly(2026, 4, 1);
        var endDate = today.AddDays(10);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), endDate, today.AddDays(-2), null, null,
            today);

        contract.DoNotRenew(today);

        Assert.Equal(ContractStatus.Active, contract.GetContractStatus(today));
        Assert.Equal(ContractStatus.Active, contract.GetContractStatus(endDate));
        Assert.Equal(ContractStatus.Completed, contract.GetContractStatus(endDate.AddDays(1)));
        Assert.Equal(ActionStatus.ActionHandled, contract.GetActionStatus(today));
    }

    [Theory]
    [InlineData(ContractAction.Terminate)]
    [InlineData(ContractAction.DoNotRenew)]
    public void Action_RejectsAlreadyHandledContract(ContractAction action)
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(10), null, null,
            today);
        contract.DoNotRenew(today);

        Assert.Throws<InvalidOperationException>(() => PerformAction(contract, action, today));
        Assert.Equal(ActionStatus.ActionHandled, contract.ActionStatus);
    }

    [Fact]
    public void DoNotRenew_AllowsCompletedContractWithRequiredAction()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), today.AddDays(-1), today.AddDays(-2), null, null,
            today);

        contract.DoNotRenew(today);

        Assert.Equal(ContractStatus.Completed, contract.GetContractStatus(today));
        Assert.Equal(ActionStatus.ActionHandled, contract.GetActionStatus(today));
    }

    [Fact]
    public void Terminate_RejectsCompletedContractWithRequiredAction()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), today.AddDays(-1), today.AddDays(-2), null, null,
            today);

        Assert.Throws<InvalidOperationException>(() => contract.Terminate(today));
        Assert.Equal(ContractStatus.Completed, contract.GetContractStatus(today));
        Assert.Equal(ActionStatus.RequiresAction, contract.GetActionStatus(today));
    }

    [Theory]
    [InlineData(ContractAction.Terminate)]
    [InlineData(ContractAction.DoNotRenew)]
    public void Action_RejectsTerminatedContract(ContractAction action)
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(-2), null, null,
            today);
        typeof(Contract)
            .GetProperty(nameof(Contract.ContractStatus))!
            .SetValue(contract, ContractStatus.Terminated);

        Assert.Throws<InvalidOperationException>(() => PerformAction(contract, action, today));
        Assert.Equal(ContractStatus.Terminated, contract.GetContractStatus(today));
        Assert.Equal(ActionStatus.RequiresAction, contract.GetActionStatus(today));
    }

    [Theory]
    [InlineData(ContractAction.Terminate)]
    [InlineData(ContractAction.DoNotRenew)]
    public void Action_RejectsUnavailableActionStatus(ContractAction action)
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(31), null, null,
            today);

        Assert.Throws<InvalidOperationException>(() => PerformAction(contract, action, today));
        Assert.Equal(ActionStatus.None, contract.GetActionStatus(today));
    }

    [Fact]
    public void Update_ManualActionDatePreservesHandledStatus()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(10), null, null,
            today);
        contract.DoNotRenew(today);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(20), null, null,
            actionDateChanged: true,
            today: today);

        Assert.Equal(today.AddDays(20), contract.ActionDate);
        Assert.Equal(ActionStatus.ActionHandled, contract.GetActionStatus(today));
    }

    [Fact]
    public void Update_AutomaticActionDateChangePreservesHandledStatus()
    {
        var today = new DateOnly(2026, 4, 1);
        var originalEndDate = today.AddDays(10);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), originalEndDate, null, 0, NoticePeriodUnit.Days,
            today);
        contract.DoNotRenew(today);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            today.AddYears(-1), today.AddDays(20), contract.ActionDate,
            0, NoticePeriodUnit.Days,
            actionDateChanged: false,
            today: today);

        Assert.Equal(today.AddDays(20), contract.ActionDate);
        Assert.Equal(ActionStatus.ActionHandled, contract.GetActionStatus(today));
    }

    [Fact]
    public void Update_SameEffectiveActionDatePreservesHandledStatus()
    {
        var today = new DateOnly(2026, 4, 1);
        var actionDate = today.AddDays(10);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, actionDate, null, null,
            today);
        contract.DoNotRenew(today);

        contract.UpdateDetails(
            contract.SupplierId, "Updated title", null,
            today.AddYears(-1), null, actionDate, null, null,
            actionDateChanged: true,
            today: today);

        Assert.Equal(ActionStatus.ActionHandled, contract.GetActionStatus(today));
    }

    [Fact]
    public void GetContractStatus_ExpiredContractReturnsCompleted()
    {
        var today = new DateOnly(2026, 4, 1);

        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddDays(-30), today.AddDays(-1), null, null, null,
            today);

        Assert.Equal(
            ContractStatus.Completed,
            contract.GetContractStatus(today));
    }
    [Fact]
    public void GetContractStatus_TerminatedStatusIsPreserved()
    {
        var today = new DateOnly(2026, 4, 1);

        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddDays(30), null, null, null, null,
            today);

        typeof(Contract)
            .GetProperty(nameof(Contract.ContractStatus))!
            .SetValue(contract, ContractStatus.Terminated);

        Assert.Equal(
            ContractStatus.Terminated,
            contract.GetContractStatus(today));
    }

    [Theory]
    [InlineData(-1, ContractStatus.Active)]
    [InlineData(0, ContractStatus.Active)]
    [InlineData(1, ContractStatus.Pending)]
    public void GetContractStatus_DerivesStatusFromStartDate(
        int startDateOffset,
        ContractStatus expectedStatus)
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddDays(startDateOffset), null, null, null, null,
            today);

        Assert.Equal(expectedStatus, contract.GetContractStatus(today));
    }

    [Fact]
    public void Update_PendingContractCanChangeStartDateAndBecomeActive()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddDays(10), null, null, null, null,
            today);

        Assert.Equal(ContractStatus.Pending, contract.GetContractStatus(today));

        contract.UpdateDetails(
            contract.SupplierId, "Updated title", null,
            today.AddDays(-1), null, null, null, null,
            actionDateChanged: false,
            today: today);

        Assert.Equal(ContractStatus.Active, contract.GetContractStatus(today));
    }

    [Theory]
    [InlineData(ContractStatus.Completed)]
    [InlineData(ContractStatus.Terminated)]
    public void Update_ClosedContractRejectsEdit(ContractStatus status)
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
        Guid.NewGuid(), "Testkontrakt", null,
        today.AddDays(-30),
        status == ContractStatus.Completed ? today.AddDays(-1) : null,
        null, null, null,
        today);

        if (status == ContractStatus.Terminated)
        {
            typeof(Contract)
                .GetProperty(nameof(Contract.ContractStatus))!
                .SetValue(contract, ContractStatus.Terminated);
        }

        Assert.Throws<InvalidOperationException>(() =>
            contract.UpdateDetails(
                contract.SupplierId, "Updated title", null,
                contract.StartDate, contract.EndDate, null, null, null,
                actionDateChanged: false,
                today: today));

        Assert.Equal("Testkontrakt", contract.Title);
    }

    [Theory]
    [InlineData(ContractStatus.Completed)]
    [InlineData(ContractStatus.Terminated)]
    public void ContractLines_CannotBeChangedOnClosedContract(ContractStatus status)
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddDays(-30),
            status == ContractStatus.Completed ? today.AddDays(-1) : null,
            null, null, null,
            today);

        if (status == ContractStatus.Terminated)
        {
            typeof(Contract)
                .GetProperty(nameof(Contract.ContractStatus))!
                .SetValue(contract, ContractStatus.Terminated);
        }

        var line = ContractLine.Create(
            Guid.NewGuid(), null, null, 100m, null, null,
            null, null, null, 1, FrequencyUnit.Month);

        Assert.Throws<InvalidOperationException>(
            () => contract.AddLine(line, today));

        Assert.Empty(contract.ContractLines);
    }

    [Fact]
    public void ContractLines_CannotBeModifiedThroughCollectionProperty()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today, null, null, null, null, today);
        var line = ContractLine.Create(
            Guid.NewGuid(), null, null, 100m, null, null,
            null, null, null, 1, FrequencyUnit.Month);
        var lines = Assert.IsAssignableFrom<ICollection<ContractLine>>(contract.ContractLines);

        Assert.True(lines.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => lines.Add(line));
        Assert.Empty(contract.ContractLines);
    }

    [Fact]
    public void History_CannotBeModifiedThroughCollectionProperty()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 4, 1), null, null, null, null,
            new DateOnly(2026, 4, 1));
        var history = ContractHistory.Create(
            contract.ContractId,
            Guid.NewGuid(),
            HistoryActionType.ContractCreated,
            "Contract created",
            null,
            null);
        var historyEntries = Assert.IsAssignableFrom<ICollection<ContractHistory>>(contract.History);

        Assert.True(historyEntries.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => historyEntries.Add(history));
        Assert.Empty(contract.History);
    }
    [Fact]
    public void Update_ActiveContractCannotChangeStartDate()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddDays(-30), null, null, null, null,
            today);

        Assert.Throws<InvalidOperationException>(() =>
            contract.UpdateDetails(
                contract.SupplierId, "Updated title", null,
                today.AddDays(-10), null, null, null, null,
                actionDateChanged: false,
                today: today));

        Assert.Equal(today.AddDays(-30), contract.StartDate);
    }
    [Fact]
    public void Update_ClearingActionDatePreservesHandledStatus()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddYears(-1), null, today.AddDays(10), null, null,
            today);

        contract.DoNotRenew(today);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            today.AddYears(-1), null, null, null, null,
            actionDateChanged: true,
            today: today);

        Assert.Null(contract.ActionDate);
        Assert.Equal(
            ActionStatus.ActionHandled,
            contract.GetActionStatus(today));
    }
    [Fact]
    public void GetContractStatus_OnEndDateReturnsActive()
    {
        var today = new DateOnly(2026, 4, 1);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            today.AddDays(-30), today, null, null, null,
            today);

        Assert.Equal(
            ContractStatus.Active,
            contract.GetContractStatus(today));
    }

    private static void PerformAction(
        Contract contract,
        ContractAction action,
        DateOnly today)
    {
        if (action == ContractAction.Terminate)
            contract.Terminate(today);
        else
            contract.DoNotRenew(today);
    }
}
