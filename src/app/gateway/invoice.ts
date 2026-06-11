import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Invoice } from '../models/invoice';

@Injectable({
  providedIn: 'root',
})
export class InvoiceService {

  private endpoint = "invoices";

  constructor(private api: ApiService) {}

  // 🔍 GET ALL
  getAll(): Observable<ApiResponse<Invoice[]>> {
    return this.api.get<ApiResponse<Invoice[]>>(this.endpoint);
  }

  // 🔍 GET BY ID
  getById(id: number): Observable<ApiResponse<Invoice>> {
    return this.api.get<ApiResponse<Invoice>>(`${this.endpoint}/${id}`);
  }

  // ➕ CREATE
  create(data: Invoice): Observable<ApiResponse<Invoice>> {
    return this.api.post<ApiResponse<Invoice>>(this.endpoint, data);
  }

  // ✏️ UPDATE
  update(id: number, data: Invoice): Observable<ApiResponse<Invoice>> {
    return this.api.put<ApiResponse<Invoice>>(`${this.endpoint}/${id}`, data);
  }

  // ❌ DELETE
  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.api.delete<ApiResponse<boolean>>(`${this.endpoint}/${id}`);
  }
}
