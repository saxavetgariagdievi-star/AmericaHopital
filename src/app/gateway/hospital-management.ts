import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Room } from '../models/room.interface';
import { Bed } from '../models/bed.interface';

@Injectable({
  providedIn: 'root',
})
export class HospitalManagementService
{
  private endpoint = "Room";
  constructor(private api: ApiService) { }
   getRooms(): Observable<ApiResponse<Room[]>>
  {
    return this.api.get<ApiResponse<Room[]>>(`${this.endpoint}/Room`);
  }
  getBeds(): Observable<ApiResponse<Bed[]>>
  {
    return this.api.get<ApiResponse<Bed[]>>(`${this.endpoint}/Bed`);
  }
  getBedsRooms(roomId: number): Observable<ApiResponse<Bed[]>>
  {
    return this.api.get<ApiResponse<Bed[]>>(`${this.endpoint}/Bed/Rooms/${roomId}`);
  }
}
