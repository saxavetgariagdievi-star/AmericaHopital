import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { MedicalRecord } from '../models/MedicalRecord';
import { HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class MedicalRecordService
{
  private endpoint = "MedicalRecord";
  constructor(private api: ApiService) { }
  getAll(): Observable<ApiResponse<MedicalRecord[]>>
  {
    return this.api.get<ApiResponse<MedicalRecord[]>>(this.endpoint);
  }
  search(keyword: string): Observable<ApiResponse<MedicalRecord[]>> {
  const params = new HttpParams().set('keyword', keyword);

  return this.api.get<ApiResponse<MedicalRecord[]>>(
    `${this.endpoint}/search`,
    { params }
  );
  }
  
}
