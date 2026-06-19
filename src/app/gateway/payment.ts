import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Payment } from '../models/payment';
import { ProcessPaymentRequest } from '../models/payment-process';

@Injectable({
  providedIn: 'root',
})
export class PaymentService
{
  // IMPORTANT: backend match
  private endpoint = "payments";

  constructor(private api: ApiService) { }

  // =========================
  // GET ALL
  // =========================
  getAll(): Observable<ApiResponse<Payment[]>>
  {
    return this.api.get<ApiResponse<Payment[]>>(
      this.endpoint
    );
  }

  // =========================
  // CREATE PAYMENT
  // =========================
  create(payment: Payment): Observable<ApiResponse<Payment>>
  {
    return this.api.post<ApiResponse<Payment>>(
      this.endpoint,
      payment
    );
  }

  // =========================
  // GET BY INVOICE
  // =========================
  getByInvoice(invoiceId: number): Observable<ApiResponse<Payment[]>>
  {
    return this.api.get<ApiResponse<Payment[]>>(
      `${this.endpoint}/invoice/${invoiceId}`
    );
  }

  // =========================
  // TOTAL BY INVOICE
  // =========================
  getTotalByInvoice(invoiceId: number)
  {
    return this.api.get<ApiResponse<number>>(
      `${this.endpoint}/invoice/${invoiceId}/total`
    );
  }

  // =========================
  // PROCESS PAYMENT (CRITICAL FIX)
  // =========================
  processPayment(data: ProcessPaymentRequest)
  {
    return this.api.post<ApiResponse<any>>(
      `${this.endpoint}/process`,
      data
    );
  }

  // =========================
  // GET BY ID
  // =========================
  getById(id: number): Observable<ApiResponse<Payment>>
  {
    return this.api.get<ApiResponse<Payment>>(
      `${this.endpoint}/${id}`
    );
  }

  // =========================
  // UPDATE
  // =========================
  update(
    id: number,
    payment: Payment
  ): Observable<ApiResponse<any>>
  {
    return this.api.put<ApiResponse<any>>(
      `${this.endpoint}/${id}`,
      payment
    );
  }

  // =========================
  // DELETE
  // =========================
  delete(id: number): Observable<ApiResponse<any>>
  {
    return this.api.delete<ApiResponse<any>>(
      `${this.endpoint}/${id}`
    );
  }
}
