import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
    Button,
    Paper,
    Stack,
    Typography,
} from "@mui/material";
import { getContractById, handleContractAction } from "../api/contractsApi";
import ContractLinesTable from "../components/ContractLinesTable";
import { ContractAction, type ContractDto } from "../types";
import {
    ActionStatus,
    ContractStatus,
    formatNoticePeriod,
    getActionStatusLabel,
    getActionStatusReason,
    getContractStatusLabel,
} from "../contractStatus";
import Detail from "../../../components/Detail";
import { useEmployee } from "../../employees/hooks/useEmployee";

function ContractDetailsPage() {
    const { contractId } = useParams<{ contractId: string }>();
    const navigate = useNavigate();
    const { selectedEmployee } = useEmployee();
    const [contract, setContract] = useState<ContractDto | null>(null);
    const [isHandlingAction, setIsHandlingAction] = useState(false);
    const [actionError, setActionError] = useState<string | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [isLoading, setIsLoading] = useState(true);

    useEffect(() => {
        if (!contractId) {
            return;
        }

        const id = contractId;

        async function loadContract() {
            try {
                const data = await getContractById(id);
                setContract(data);
            } catch (error: unknown) {
                if (error instanceof Error) {
                    setError(error.message);
                } else {
                    setError("An unknown error occurred while fetching the contract.");
                }
            } finally {
                setIsLoading(false);
            }
        }

        loadContract();
    }, [contractId]);

    if (!contractId) {
        return <div>Error: Contract ID is missing.</div>;
    }

    if (isLoading) {
        return <div>Loading contract...</div>;
    }

    if (error) {
        return <div>Error: {error}</div>;
    }

    if (!contract) {
        return <div>Contract was not found.</div>;
    }

    const hasAvailableAction =
        contract.actionStatus === ActionStatus.Upcoming ||
        contract.actionStatus === ActionStatus.RequiresAction;
    const isOpenContract =
        contract.contractStatus === ContractStatus.Pending ||
        contract.contractStatus === ContractStatus.Active;
    const canTerminate = hasAvailableAction && isOpenContract;
    const canDoNotRenew =
        (hasAvailableAction && isOpenContract) ||
        (contract.contractStatus === ContractStatus.Completed &&
            contract.actionStatus === ActionStatus.RequiresAction);

    async function performContractAction(action: ContractAction) {
        if (!selectedEmployee || !contractId) {
            setActionError("Select an employee before performing this action.");
            return;
        }

        setActionError(null);
        setIsHandlingAction(true);
        try {
            await handleContractAction(
                contractId,
                selectedEmployee.employeeId,
                action,
            );
            setContract(await getContractById(contractId));
        } catch (error: unknown) {
            setActionError(
                error instanceof Error ? error.message : "The action could not be completed.",
            );
        } finally {
            setIsHandlingAction(false);
        }
    }
    const isEditable =
        contract.contractStatus !== ContractStatus.Completed &&
        contract.contractStatus !== ContractStatus.Terminated;

    return (
        <div>
            <Stack
                direction="row"
                sx={{ mb: 3, justifyContent: "space-between", alignItems: "center" }}
            >
                <Typography variant="h4">{contract.title}</Typography>
                <Stack direction="row" spacing={1}>
                    {canTerminate && (
                        <Button
                            variant="outlined"
                            onClick={() => performContractAction(ContractAction.Terminate)}
                            disabled={isHandlingAction || !selectedEmployee}
                        >
                            {isHandlingAction ? "Saving..." : "Terminate"}
                        </Button>
                    )}
                    {canDoNotRenew && (
                        <Button
                            variant="outlined"
                            onClick={() => performContractAction(ContractAction.DoNotRenew)}
                            disabled={isHandlingAction || !selectedEmployee}
                        >
                            {isHandlingAction ? "Saving..." : "Do not renew"}
                        </Button>
                    )}
                    {isEditable && (
                        <Button
                            variant="contained"
                            onClick={() => navigate(`/contracts/${contract.contractId}/edit`)}
                        >
                            Edit Contract
                        </Button>
                    )}
                </Stack>
            </Stack>

            <Stack direction="row" spacing={1} sx={{ mb: 3, alignItems: "center", color: "text.secondary" }}>
                <Typography variant="caption">
                    Last activity by:
                </Typography>

                <Typography variant="caption" sx={{ color: "text.primary", fontWeight: 600 }}>
                    {contract.lastHandledBy ?? "Unknown"}
                </Typography>

                <Typography variant="caption">
                    {`at ${contract.lastHandledAt
                        ? new Date(contract.lastHandledAt).toLocaleString("da-DK")
                        : "Unknown date"}`}
                </Typography>
            </Stack>

            {actionError && <Typography color="error" sx={{ mb: 2 }}>{actionError}</Typography>}

            <Paper sx={{ p: 3 }}>
                <Stack spacing={2}>
                    <Detail label="Contract ID" value={contract.contractId} />
                    <Detail label="Description" value={contract.description} />
                    <Detail label="Start date" value={contract.startDate} />
                    <Detail label="End date" value={contract.endDate} />
                    <Detail label="Action date" value={contract.actionDate} />
                    <Detail
                        label="Notice period"
                        value={formatNoticePeriod(
                            contract.noticePeriodValue,
                            contract.noticePeriodUnit,
                        )}
                    />
                    <Detail
                        label="Contract status"
                        value={getContractStatusLabel(contract.contractStatus)}
                    />
                    <Detail
                        label="Action status"
                        value={getActionStatusLabel(contract.actionStatus)}
                    />
                    <Typography variant="body2" color="text.secondary">
                        {getActionStatusReason(contract.actionStatus)}
                    </Typography>
                    <Detail label="Supplier Name" value={contract.supplierName} />
                </Stack>
            </Paper>

            <Typography variant="h5" sx={{ mt: 5, mb: 2 }}>
                Contract lines
            </Typography>

            <ContractLinesTable contractLines={contract.contractLines} />
        </div>
    );
}

export default ContractDetailsPage;