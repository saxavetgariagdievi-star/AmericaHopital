import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { ApiResponse } from '../models/api-response';
import { MedicalRecord } from '../models/MedicalRecord'; // İnterfeys modeliniz

@Injectable({
  providedIn: 'root',
})
export class MedicalRecordService
{
  private endpoint = 'MedicalRecord';

  constructor(private api: ApiService) { }

  // ================= GET ALL =================
  getAll(): Observable<ApiResponse<MedicalRecord[]>>
  {
    return this.api.get<ApiResponse<MedicalRecord[]>>(this.endpoint);
  }

  // ================= GET BY ID =================
  // Sizin backend [{ id: 5, ... }] massivi qaytardığı üçün daxili tip MedicalRecord[] edildi
  getById(id: number): Observable<ApiResponse<MedicalRecord[]>>
  {
    return this.api.get<ApiResponse<MedicalRecord[]>>(
      `${this.endpoint}/${id}`
    );
  }

  // ================= GET BY PATIENT =================
  getByPatientId(patientId: number): Observable<ApiResponse<MedicalRecord[]>>
  {
    return this.api.get<ApiResponse<MedicalRecord[]>>(
      `${this.endpoint}/patient/${patientId}`
    );
  }

  // ================= SEARCH =================
  search(keyword: string): Observable<ApiResponse<MedicalRecord[]>>
  {
    const params = new HttpParams().set('keyword', keyword);

    return this.api.get<ApiResponse<MedicalRecord[]>>(
      `${this.endpoint}/search`,
      { params }
    );
  }

  // ================= CREATE =================
  // 'any' silindi, model MedicalRecord tipinə salındı
  create(model: MedicalRecord): Observable<ApiResponse<MedicalRecord>>
  {
    return this.api.post<ApiResponse<MedicalRecord>>(this.endpoint, model);
  }

  // ================= UPDATE =================
  // 'any' silindi, model MedicalRecord tipinə salındı
  update(id: number, model: MedicalRecord): Observable<ApiResponse<MedicalRecord>>
  {
    return this.api.put<ApiResponse<MedicalRecord>>(
      `${this.endpoint}/${id}`,
      model
    );
  }

  // ================= DELETE =================
  // 'any' silindi, PatientService-də olduğu kimi ApiResponse<boolean> edildi
  delete(id: number)
  {
    return this.api.delete(`${this.endpoint}/${id}`);
  }
}
