import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { ApiResponse } from '../models/api-response';
import { Bed } from '../models/bed.interface';

import { CreateBedDto } from './create-bed.model';
import { UpdateBedDto } from './update-bed.model';

@Injectable({
  providedIn: 'root',
})
export class BedService
{

  private endpoint = "Bed";

  constructor(private api: ApiService) { }

  // ================= GET ALL =================
  getAll(): Observable<ApiResponse<Bed[]>>
  {
    return this.api.get<ApiResponse<Bed[]>>(this.endpoint);
  }

  // ================= GET BY ID =================
  getById(id: number): Observable<ApiResponse<Bed>>
  {
    return this.api.get<ApiResponse<Bed>>(`${this.endpoint}/${id}`);
  }

  // ================= GET BY ROOM =================
  getByRoom(roomId: number): Observable<ApiResponse<Bed[]>>
  {
    return this.api.get<ApiResponse<Bed[]>>(`${this.endpoint}/room/${roomId}`);
  }

  // ================= CREATE =================
  create(data: CreateBedDto): Observable<ApiResponse<Bed>>
  {
    return this.api.post<ApiResponse<Bed>>(this.endpoint, data);
  }

  // ================= UPDATE =================
  update(id: number, data: UpdateBedDto): Observable<ApiResponse<Bed>>
  {
    return this.api.put<ApiResponse<Bed>>(`${this.endpoint}/${id}`, data);
  }

  // ================= DELETE =================
  delete(id: number): Observable<any>
  {
    return this.api.delete(`${this.endpoint}/${id}`);
  }

  // ================= OCCUPY =================
  occupy(id: number, patientId: number): Observable<any>
  {
    return this.api.put(`${this.endpoint}/occupy/${id}`, { patientId });
  }

  // ================= RELEASE =================
  release(id: number): Observable<any>
  {
    return this.api.put(`${this.endpoint}/release/${id}`, {});
  }
}
