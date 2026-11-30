using Api.Contracts;
using ContractManagement.Domain.Entities;
using ContractManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;

namespace Tests.Integration.Contracts;

[Collection("Integration tests")]
public class ClosedContractUpdateTests : BaseIntegrationTest
{
    private static readonly Guid EmployeeId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    public ClosedContractUpdateTests(IntegrationTestWebAppFactory factory)
        : base(factory)
    {
    }

    [Theory]
    [InlineData(ContractStatus.Completed)]
    [InlineData(ContractStatus.Terminated)]
    public async Task Update_ClosedContract_ReturnsConflictWithoutChanges(
        ContractStatus status)
    {
        var supplier = Supplier.Create(
            "Closed contract supplier", "Testvej 1", "12345679",
            null, null, null);
        DbContext.Suppliers.Add(supplier);
        var catalogItem = new CatalogItem
        {
            CatalogItemId = Guid.NewGuid(),
            Name = "Test item",
            Type = CatalogItemType.Product
        };
        DbContext.CatalogItems.Add(catalogItem);
        await EnsureEmployeeExists(EmployeeId, "Test Employee", "test@example.com");

        var today = new DateOnly(2026, 4, 1);

        var contract = Contract.Create(
            supplier.SupplierId, "Original title", "Original description",
            today.AddDays(-30),
            status == ContractStatus.Completed ? today.AddDays(-1) : null,
            null, null, null, today);

        var line = ContractLine.Create(
            catalogItem.CatalogItemId, null, null, 100m, null, null,
            null, null, null, 1, FrequencyUnit.Month);

        contract.AddLine(
            line,
            status == ContractStatus.Completed
                ? today.AddDays(-1)
                : today);

        DbContext.Contracts.Add(contract);
        await DbContext.SaveChangesAsync();

        if (status == ContractStatus.Terminated)
        {
            DbContext.Entry(contract)
                .Property(c => c.ContractStatus)
                .CurrentValue = ContractStatus.Terminated;

            await DbContext.SaveChangesAsync();
        }

        var originalLineCount = contract.ContractLines.Count;
        DbContext.ChangeTracker.Clear();

        var request = new UpdateContractRequest(
            supplier.SupplierId,
            "Changed title",
            "Changed description",
            today,
            null,
            null,
            false,
            null,
            null,
            new List<UpdateContractLineRequest>(),
            EmployeeId);

        var response = await Client.PutAsJsonAsync(
            $"/api/contracts/{contract.ContractId}", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        DbContext.ChangeTracker.Clear();

        var persisted = await DbContext.Contracts
        .Include(c => c.ContractLines)
        .SingleAsync(c => c.ContractId == contract.ContractId);

        Assert.Equal("Original title", persisted.Title);
        Assert.Equal("Original description", persisted.Description);
        Assert.Equal(status, persisted.GetContractStatus(today));

        var persistedLine = Assert.Single(persisted.ContractLines);
        Assert.Equal(line.ContractLineId, persistedLine.ContractLineId);
        Assert.Equal(100m, persistedLine.Price);

        Assert.False(await DbContext.ContractHistories
            .AnyAsync(history => history.ContractId == contract.ContractId));
    }
}
