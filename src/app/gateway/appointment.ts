import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Appointment } from '../models/Appointment';

@Injectable({
  providedIn: 'root',
})
export class AppointmentService
{
  private endpoint = "Appointment";
  constructor(private api: ApiService) { }
  getAll(): Observable<ApiResponse<Appointment[]>>
  {
    return this.api.get<ApiResponse<Appointment[]>>(this.endpoint);
  }
  delete(id: number)
  {
    return this.api.delete(`${this.endpoint}/${id}`);
  }
  create(data: any): Observable<ApiResponse<Appointment[]>>
  {
    return this.api.post<ApiResponse<Appointment[]>>(this.endpoint, data);
  }
  update(id: number, data: any)
  {
    return this.api.put(`${this.endpoint}/${id}`, data);
  }

}
