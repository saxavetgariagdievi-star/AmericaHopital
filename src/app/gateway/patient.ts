import { Injectable } from '@angular/core';
import { ApiService } from './api.service'; // Öz ApiService yolunu yaz
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Patient } from '../models/patient.interface';
import { UpdatePatient } from '../models/update-patient.interface';

@Injectable({
  providedIn: 'root'
})
export class PatientService
{

  // Endpoint prefiksini tam təyin edirik
  private endpoint = 'Patient';

  constructor(private api: ApiService) { }

  // ==========================================
  // GET /api/Patient/me
  // ==========================================
  getMyProfile(): Observable<ApiResponse<Patient>>
  {
    return this.api.get<ApiResponse<Patient>>(`${this.endpoint}/me`);
  }

  // ==========================================
  // PUT /api/Patient/{id}
  // ==========================================
  update(id: number, dto: UpdatePatient): Observable<ApiResponse<Patient>>
  {
    return this.api.put<ApiResponse<Patient>>(`${this.endpoint}/${id}`, dto);
  }

  // ==========================================
  // DELETE /api/Patient/{id}
  // ==========================================
  delete(id: number): Observable<ApiResponse<boolean>>
  {
    return this.api.delete<ApiResponse<boolean>>(`${this.endpoint}/${id}`);
  }
  // ==========================================
  // POST /api/Patient
  // ==========================================
  create(dto: UpdatePatient): Observable<ApiResponse<Patient>>
  {
    // Backend-in gözlədiyi endpoint: /api/Patient
    return this.api.post<ApiResponse<Patient>>(this.endpoint, dto);
  }
}
