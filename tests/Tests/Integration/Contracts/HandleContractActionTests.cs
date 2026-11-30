using Application.Contracts.CreateContract;
using ContractManagement.Domain.Entities;
using ContractManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;

namespace Tests.Integration.Contracts;

[Collection("Integration tests")]
public class HandleContractActionTests : BaseIntegrationTest
{
    private static readonly Guid EmployeeId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    public HandleContractActionTests(IntegrationTestWebAppFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task DoNotRenew_PersistsActionAndSpecificHistory()
    {
        var contractId = await CreateActionableContractAsync();

        var response = await PostActionAsync(contractId, ContractAction.DoNotRenew);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        DbContext.ChangeTracker.Clear();

        var contract = await DbContext.Contracts
            .AsNoTracking()
            .SingleAsync(item => item.ContractId == contractId);
        Assert.Equal(ContractStatus.Active, contract.ContractStatus);
        Assert.Equal(ActionStatus.ActionHandled, contract.ActionStatus);

        var history = await DbContext.ContractHistories
            .AsNoTracking()
            .SingleAsync(item =>
                item.ContractId == contractId &&
                item.ActionType == HistoryActionType.ContractNotRenewed);
        Assert.Equal(HistoryActionType.ContractNotRenewed, history.ActionType);
        Assert.Equal(EmployeeId, history.EmployeeId);

        var duplicateResponse = await PostActionAsync(contractId, ContractAction.DoNotRenew);
        Assert.Equal(HttpStatusCode.BadRequest, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task DoNotRenew_AllowsCompletedContractWithRequiredAction()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var contractId = await CreateActionableContractAsync(today.AddDays(-1));

        var response = await PostActionAsync(contractId, ContractAction.DoNotRenew);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        DbContext.ChangeTracker.Clear();

        var contract = await DbContext.Contracts
            .AsNoTracking()
            .SingleAsync(item => item.ContractId == contractId);
        Assert.Equal(ContractStatus.Completed, contract.GetContractStatus(today));
        Assert.Equal(ActionStatus.ActionHandled, contract.GetActionStatus(today));

        var history = await DbContext.ContractHistories
            .AsNoTracking()
            .SingleAsync(item =>
                item.ContractId == contractId &&
                item.ActionType == HistoryActionType.ContractNotRenewed);
        Assert.Equal(HistoryActionType.ContractNotRenewed, history.ActionType);
    }

    [Fact]
    public async Task Terminate_RejectsCompletedContractWithRequiredAction()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var contractId = await CreateActionableContractAsync(today.AddDays(-1));

        var response = await PostActionAsync(contractId, ContractAction.Terminate);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        DbContext.ChangeTracker.Clear();

        var contract = await DbContext.Contracts
            .AsNoTracking()
            .SingleAsync(item => item.ContractId == contractId);
        Assert.Equal(ContractStatus.Completed, contract.GetContractStatus(today));
        Assert.Equal(ActionStatus.RequiresAction, contract.GetActionStatus(today));
        Assert.False(await DbContext.ContractHistories
            .AnyAsync(item => item.ContractId == contractId &&
                item.ActionType == HistoryActionType.ContractTerminated));
    }

    [Fact]
    public async Task Terminate_PersistsTerminatedStatusAndSpecificHistory()
    {
        var contractId = await CreateActionableContractAsync();

        var response = await PostActionAsync(contractId, ContractAction.Terminate);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        DbContext.ChangeTracker.Clear();

        var contract = await DbContext.Contracts
            .AsNoTracking()
            .SingleAsync(item => item.ContractId == contractId);
        Assert.Equal(ContractStatus.Terminated, contract.ContractStatus);
        Assert.Equal(ActionStatus.ActionHandled, contract.ActionStatus);

        var history = await DbContext.ContractHistories
            .AsNoTracking()
            .SingleAsync(item =>
                item.ContractId == contractId &&
                item.ActionType == HistoryActionType.ContractTerminated);
        Assert.Equal(HistoryActionType.ContractTerminated, history.ActionType);
        Assert.Equal(EmployeeId, history.EmployeeId);
    }

    [Fact]
    public async Task Renew_IsRejectedWithoutChangingContractOrHistory()
    {
        var contractId = await CreateActionableContractAsync();
        var historyCountBefore = await DbContext.ContractHistories
            .CountAsync(item => item.ContractId == contractId);

        var response = await PostActionAsync(contractId, ContractAction.Renew);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        DbContext.ChangeTracker.Clear();

        var contract = await DbContext.Contracts
            .AsNoTracking()
            .SingleAsync(item => item.ContractId == contractId);
        Assert.Equal(ActionStatus.None, contract.ActionStatus);
        Assert.Equal(ContractStatus.Active, contract.ContractStatus);
        Assert.Equal(historyCountBefore, await DbContext.ContractHistories
            .CountAsync(item => item.ContractId == contractId));
    }

    private async Task<Guid> CreateActionableContractAsync(DateOnly? endDate = null)
    {
        var supplier = Supplier.Create(
            "Action status supplier",
            "Testvej 1",
            "12345679",
            null,
            null,
            null);
        DbContext.Suppliers.Add(supplier);
        await EnsureEmployeeExists(EmployeeId, "Test Employee", "test@example.com");
        await DbContext.SaveChangesAsync();

        var createResponse = await Client.PostAsJsonAsync(
            "/api/contracts",
            new CreateContractCommand(
                supplier.SupplierId,
                "Action status contract",
                null,
                DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1)),
                endDate,
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-2)),
                null,
                null,
                [],
                EmployeeId));
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        return await createResponse.Content.ReadFromJsonAsync<Guid>();
    }

    private Task<HttpResponseMessage> PostActionAsync(
        Guid contractId,
        ContractAction action) =>
        Client.PostAsJsonAsync(
            $"/api/contracts/{contractId}/handle-action",
            new { EmployeeId, Action = action });
}
