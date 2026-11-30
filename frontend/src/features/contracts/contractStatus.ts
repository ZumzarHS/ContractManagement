export const ContractStatus = {
    Pending: 0,
    Active: 1,
    Completed: 2,
    Terminated: 3,
} as const;

export const ActionStatus = {
    None: 0,
    Upcoming: 1,
    RequiresAction: 2,
    ActionHandled: 3,
} as const;

export function getActionStatusReason(status: number): string {
    switch (status) {
        case ActionStatus.Upcoming:
            return "The action date is within the next 30 days.";
        case ActionStatus.RequiresAction:
            return "The action date has been reached or passed.";
        case ActionStatus.ActionHandled:
            return "The current action has been handled.";
        default:
            return "No action currently requires attention.";
    }
}

export function getContractStatusLabel(status: number): string {
    return ["Pending", "Active", "Completed", "Terminated"][status] ?? "Unknown";
}

export function getActionStatusLabel(status: number): string {
    return ["None", "Upcoming", "Requires action", "Action handled"][status] ?? "Unknown";
}

export function formatNoticePeriod(
    value: number | null,
    unit: number | null,
): string | null {
    if (value === null || unit === null) {
        return null;
    }

    let unitLabel: string;

    switch (unit) {
        case 0:
            unitLabel = "days";
            break;
        case 1:
            unitLabel = "months";
            break;
        case 2:
            unitLabel = "years";
            break;
        default:
            return "Unknown";
    }

    return `${value} ${unitLabel}`;
}