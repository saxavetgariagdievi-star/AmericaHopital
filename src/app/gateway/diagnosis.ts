import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';

import { ApiResponse } from '../models/api-response';
import { Diagnosis } from '../models/Diagnosis';
import { CreateDiagnosisDto } from '../models/create-diagnosis.dto';
import { UpdateDiagnosisDto } from '../models/update-diagnosis.dto';

@Injectable({
  providedIn: 'root',
})
export class DiagnosisService
{

  private endpoint = "Diagnosis";

  constructor(private api: ApiService) { }

  getAll(): Observable<ApiResponse<Diagnosis[]>>
  {
    return this.api.get<ApiResponse<Diagnosis[]>>(this.endpoint);
  }

  getById(id: number): Observable<ApiResponse<Diagnosis>>
  {
    return this.api.get<ApiResponse<Diagnosis>>(`${this.endpoint}/${id}`);
  }

  create(model: CreateDiagnosisDto): Observable<ApiResponse<Diagnosis>>
  {
    return this.api.post<ApiResponse<Diagnosis>>(this.endpoint, model);
  }

  update(id: number, model: UpdateDiagnosisDto): Observable<ApiResponse<Diagnosis>>
  {
    return this.api.put<ApiResponse<Diagnosis>>(`${this.endpoint}/${id}`, model);
  }

  delete(id: number): Observable<ApiResponse<boolean>>
  {
    return this.api.delete<ApiResponse<boolean>>(`${this.endpoint}/${id}`);
  }
}
