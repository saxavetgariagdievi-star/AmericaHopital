import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Room } from '../models/room.interface';
import { CreateRoomDto } from '../models/creat-room.dto';
import { UpdateRoomDto } from '../models/update-room.dto';

@Injectable({
  providedIn: 'root',
})
export class RoomService
{

  private endpoint = "Room";

  constructor(private api: ApiService) { }

  // GET ALL
  getAll(): Observable<ApiResponse<Room[]>>
  {
    return this.api.get<ApiResponse<Room[]>>(this.endpoint);
  }

  // GET BY ID
  getById(id: number): Observable<ApiResponse<Room>>
  {
    return this.api.get<ApiResponse<Room>>(`${this.endpoint}/${id}`);
  }

  // CREATE
  create(data: CreateRoomDto)
  {
    return this.api.post(this.endpoint, data);
  }

  update(id: number, data: UpdateRoomDto)
  {
    return this.api.put(`${this.endpoint}/${id}`, data);
  }

  // DELETE
  delete(id: number)
  {
    return this.api.delete(`${this.endpoint}/${id}`);
  }
}
