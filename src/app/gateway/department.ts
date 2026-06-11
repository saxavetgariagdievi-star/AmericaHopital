import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Department } from '../models/department.interface';

@Injectable({
  providedIn: 'root',
})
export class DepartmentService
{
  private endpoint = "Department";

  constructor(private api: ApiService) { }

  getAll(): Observable<ApiResponse<Department[]>>
  {
    return this.api.get<ApiResponse<Department[]>>(this.endpoint);
  }
  
}
