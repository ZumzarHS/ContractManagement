export const ContractAction = {
    Renew: 0,
    Terminate: 1,
    DoNotRenew: 2,
} as const;

export type ContractAction = typeof ContractAction[keyof typeof ContractAction];

export interface ContractListDto {
    contractId: string;
    title: string;
    description: string | null;
    startDate: string;
    endDate: string | null;
    actionDate: string | null;
    isActionDateManuallySet: boolean;
    noticePeriodValue: number | null;
    noticePeriodUnit: number | null;
    contractStatus: number;
    actionStatus: number;
    supplierId: string;
    supplierName: string;
}

export interface ContractDto extends ContractListDto {
    contractLines: ContractLineDto[];
    lastHandledBy: string | null;
    lastHandledAt: string | null;
}

export interface ContractLineDto {
    contractLineId: string;
    catalogItemId: string;
    catalogItemName: string;
    producer: string | null;
    model: string | null;
    price: number;
    quantity: number | null;
    description: string | null;
    initialAmount: number | null;
    deliveryFrequencyInterval: number | null;
    deliveryFrequencyUnit: number | null;
    paymentFrequencyInterval: number;
    paymentFrequencyUnit: number;
}

export interface CreateContractRequest {
    supplierId: string;
    title: string;
    description: string | null;
    startDate: string;
    endDate: string | null;
    actionDate: string | null;
    noticePeriodValue: number | null;
    noticePeriodUnit: number | null;
    contractLines: CreateContractLineRequest[];
    employeeId: string;
}

export interface CreateContractLineRequest {
    catalogItemId: string;
    producer: string | null;
    model: string | null;
    price: number;
    quantity: number | null;
    description: string | null;
    initialAmount: number | null;
    deliveryFrequencyInterval: number | null;
    deliveryFrequencyUnit: number | null;
    paymentFrequencyInterval: number;
    paymentFrequencyUnit: number;
}

export interface UpdateContractRequest {
    supplierId: string;
    title: string;
    description: string | null;
    startDate: string;
    endDate: string | null;
    actionDate: string | null;
    actionDateChanged: boolean;
    noticePeriodValue: number | null;
    noticePeriodUnit: number | null;
    contractLines: UpdateContractLineRequest[];
    employeeId: string;
}

export interface UpdateContractLineRequest extends CreateContractLineRequest {
    contractLineId: string | null;
}