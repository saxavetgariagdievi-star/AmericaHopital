export interface ProcessPaymentRequest
{
    invoiceId: number;
    amount: number;
    method: number;
}