export interface Payment
{
    amount: number;
    invoiceId: number;
    method: number;
    status: number;
    transactionCode?: string;
}
