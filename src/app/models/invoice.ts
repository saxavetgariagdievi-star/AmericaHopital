export interface Invoice
{
    id: number;
    amount: number;
    patientId: number;
    isPaid: boolean;
    dueDate?: string;
    totalPaid?: number;
}
