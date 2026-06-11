import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Hospital } from '../models/hospital.model';

@Injectable({
  providedIn: 'root',
})
export class HospitalService {

  private endpoint = "Hospital";

  constructor(private api: ApiService) { }

  getAll(): Observable<ApiResponse<Hospital[]>> {
    return this.api.get<ApiResponse<Hospital[]>>(this.endpoint);
  }

  getById(id: number): Observable<ApiResponse<Hospital>> {
    return this.api.get<ApiResponse<Hospital>>(`${this.endpoint}/${id}`);
  }

  create(model: Hospital): Observable<ApiResponse<Hospital>> {
    return this.api.post<ApiResponse<Hospital>>(this.endpoint, model);
  }

  update(id: number, model: Hospital): Observable<ApiResponse<Hospital>> {
    return this.api.put<ApiResponse<Hospital>>(`${this.endpoint}/${id}`, model);
  }

  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.api.delete<ApiResponse<boolean>>(`${this.endpoint}/${id}`);
  }
}
