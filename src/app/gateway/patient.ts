import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Patient } from '../models/patient.interface';

@Injectable({
  providedIn: 'root',
})
export class PatientService
{

  private endpoint = "Patient";

  constructor(private api: ApiService) { }

  // GET ALL
  getAll(): Observable<ApiResponse<Patient[]>>
  {
    return this.api.get<ApiResponse<Patient[]>>(this.endpoint);
  }

  // GET BY ID
  getById(id: number): Observable<ApiResponse<Patient>>
  {
    return this.api.get<ApiResponse<Patient>>(`${this.endpoint}/${id}`);
  }

  // CREATE
  create(model: Patient): Observable<ApiResponse<Patient>>
  {
    return this.api.post<ApiResponse<Patient>>(this.endpoint, model);
  }

  // UPDATE
  update(id: number, model: Patient): Observable<ApiResponse<Patient>>
  {
    return this.api.put<ApiResponse<Patient>>(`${this.endpoint}/${id}`, model);
  }

  // DELETE
  delete(id: number): Observable<ApiResponse<boolean>>
  {
    return this.api.delete<ApiResponse<boolean>>(`${this.endpoint}/${id}`);
  }
}
