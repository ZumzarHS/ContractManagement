import { apiGet, apiPost, apiPostNoContent, apiPut } from "../../../lib/apiClient";
import type {
    ContractAction,
    ContractDto,
    CreateContractRequest,
    UpdateContractRequest,
} from "../types";

export function getContracts(): Promise<ContractDto[]> {
    return apiGet<ContractDto[]>("/contracts");
}

export function getContractById(contractId: string): Promise<ContractDto> {
    return apiGet<ContractDto>(`/contracts/${contractId}`);
}

export function createContract(contract: CreateContractRequest): Promise<string> {
    return apiPost<CreateContractRequest, string>("/contracts", contract);
}

export function updateContractById(contractId: string,contract: UpdateContractRequest,): Promise<void> {
    return apiPut<UpdateContractRequest>(`/contracts/${contractId}`, contract);
}

export function handleContractAction(
    contractId: string,
    employeeId: string,
    action: ContractAction,
): Promise<void> {
    return apiPostNoContent(`/contracts/${contractId}/handle-action`, {
        employeeId,
        action,
    });
}
