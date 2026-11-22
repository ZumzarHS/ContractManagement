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
                null));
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
                null));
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
                null));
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
            null);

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
            unit);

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
            null, 0, NoticePeriodUnit.Months);

        Assert.Equal(endDate, contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Create_MissingActionDateDataLeavesActionDateNull()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), null,
            null, null, null);

        Assert.Null(contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Create_MissingNoticePeriodPartLeavesActionDateNull()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, null, NoticePeriodUnit.Months);

        Assert.Null(contract.ActionDate);
    }

    [Fact]
    public void Create_ManualActionDateIsMarkedManual()
    {
        var manualDate = new DateOnly(2026, 12, 15);
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            manualDate, 3, NoticePeriodUnit.Months);

        Assert.Equal(manualDate, contract.ActionDate);
        Assert.True(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Update_AutomaticActionDateRecalculatesForEndDateAndNoticePeriod()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, 3, NoticePeriodUnit.Months);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 8, 31),
            contract.ActionDate, 6, NoticePeriodUnit.Months,
            actionDateChanged: false);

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
            manualDate, 3, NoticePeriodUnit.Months);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2028, 6, 1),
            manualDate, 12, NoticePeriodUnit.Months,
            actionDateChanged: false);

        Assert.Equal(manualDate, contract.ActionDate);
        Assert.True(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Update_CanOverrideAutomaticDateManually()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, 3, NoticePeriodUnit.Months);
        var manualDate = new DateOnly(2026, 11, 20);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            manualDate, 3, NoticePeriodUnit.Months,
            actionDateChanged: true);

        Assert.Equal(manualDate, contract.ActionDate);
        Assert.True(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Update_ClearingManualDateRestoresAutomaticCalculation()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            new DateOnly(2026, 11, 20), 3, NoticePeriodUnit.Months);

        contract.UpdateDetails(
            contract.SupplierId, "Testkontrakt", null,
            new DateOnly(2026, 1, 1), new DateOnly(2027, 4, 1),
            null, 3, NoticePeriodUnit.Months,
            actionDateChanged: true);

        Assert.Equal(new DateOnly(2027, 1, 1), contract.ActionDate);
        Assert.False(contract.IsActionDateManuallySet);
    }

    [Fact]
    public void Create_ActionDateMayBeBeforeStartDate()
    {
        var contract = Contract.Create(
            Guid.NewGuid(), "Testkontrakt", null,
            new DateOnly(2027, 6, 1), new DateOnly(2027, 12, 31),
            null, 1, NoticePeriodUnit.Years);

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
            null, period, NoticePeriodUnit.Months);

        Assert.Equal(
            new DateOnly(expectedYear, expectedMonth, expectedDay),
            contract.ActionDate);
    }
}
