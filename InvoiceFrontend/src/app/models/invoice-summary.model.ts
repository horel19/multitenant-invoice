export interface InvoiceSummary {
    companyName: string;
    projectName: string;
    totalHoursWorked: number;
    hourlyRate: number;
    totalAmountOwed: number;
    totalLogCount: number;
    generatedAt: string;
}