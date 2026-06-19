import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Prescription } from '../models/Prescription.interface';

@Injectable({
  providedIn: 'root',
})
export class PrescriptionService
{

  private endpoint = 'Prescription';

  constructor(private api: ApiService) { }

  // ================= GET ALL =================
  getAll(): Observable<ApiResponse<Prescription[]>>
  {
    return this.api.get<ApiResponse<Prescription[]>>(this.endpoint);
  }

  // ================= GET BY ID =================
  getById(id: number): Observable<ApiResponse<Prescription>>
  {
    return this.api.get<ApiResponse<Prescription>>(`${this.endpoint}/${id}`);
  }

  // ================= CREATE =================
  create(data: Prescription): Observable<ApiResponse<Prescription>>
  {
    return this.api.post<ApiResponse<Prescription>>(this.endpoint, data);
  }

  // ================= UPDATE =================
  update(id: number, data: Prescription): Observable<ApiResponse<Prescription>>
  {
    return this.api.put<ApiResponse<Prescription>>(`${this.endpoint}/${id}`, data);
  }

  // ================= DELETE =================
  delete(id: number): Observable<ApiResponse<any>>
  {
    return this.api.delete<ApiResponse<any>>(`${this.endpoint}/${id}`);
  }

  // ================= SEARCH (keyword) =================
  search(keyword: string): Observable<ApiResponse<Prescription[]>>
  {
    return this.api.get<ApiResponse<Prescription[]>>(
      `${this.endpoint}/search?keyword=${keyword}`
    );
  }

  // ================= GET BY PATIENT ID =================
  getByPatientId(patientId: number): Observable<ApiResponse<Prescription[]>>
  {
    return this.api.get<ApiResponse<Prescription[]>>(
      `${this.endpoint}/patient/${patientId}`
    );
  }
}
