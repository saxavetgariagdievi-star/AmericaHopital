import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Consultation } from '../models/consultation.model';
@Injectable({
  providedIn: 'root',
})
export class ConsultationService
{
  private endpoint = "Consultation";
  constructor(
    private api: ApiService
  ) { }
  // =========================
  // GET ALL
  // GET api/Consultation
  // =========================
  getAll(): Observable<ApiResponse<Consultation[]>>
  {
    return this.api.get<ApiResponse<Consultation[]>>(
      this.endpoint
    );
  }
  // =========================
  // GET BY ID
  // GET api/Consultation/{id}
  // =========================
  getById(id: number): Observable<ApiResponse<Consultation>>
  {
    return this.api.get<ApiResponse<Consultation>>(
      `${this.endpoint}/${id}`
    );
  }

  // =========================
  // CREATE
  // POST api/Consultation
  // =========================
  create(data: any): Observable<ApiResponse<Consultation>>
  {
    return this.api.post<ApiResponse<Consultation>>(
      this.endpoint,
      data
    );
  }
  // =========================
  // UPDATE
  // PUT api/Consultation/{id}
  // =========================
  update(
    id: number,
    data: any
  ): Observable<ApiResponse<any>>
  {
    return this.api.put<ApiResponse<any>>(
      `${this.endpoint}/${id}`,
      data
    );
  }

  // =========================
  // DELETE
  // DELETE api/Consultation/{id}
  // =========================
  delete(id: number): Observable<ApiResponse<any>>
  {
    return this.api.delete<ApiResponse<any>>(
      `${this.endpoint}/${id}`
    );
  }
  // =========================
  // CHANGE STATUS
  // PATCH api/Consultation/status
  // =========================
  changeStatus(
    consultationId: number,
    status: number
  ): Observable<ApiResponse<any>>
  {
    return this.api.patch<ApiResponse<any>>(
      `${this.endpoint}/status?consultationId=${consultationId}&status=${status}`,
      {}
    );

  }
  // =========================
  // GENERATE OTP
  // POST api/Consultation/otp/generate
  // =========================
  generateOtp(
    data: any
  ): Observable<ApiResponse<any>>
  {

    return this.api.post<ApiResponse<any>>(
      `${this.endpoint}/otp/generate`,
      data
    );

  }
  // =========================
  // VERIFY OTP
  // POST api/Consultation/otp/verify
  // =========================
  verifyOtp(
    data: any
  ): Observable<ApiResponse<any>>
  {

    return this.api.post<ApiResponse<any>>(
      `${this.endpoint}/otp/verify`,
      data
    );

  }
  // =========================
  // GET ACTIVE OTP
  // GET api/Consultation/otp/{consultationId}
  // =========================
  getActiveOtp(
    consultationId: number
  ): Observable<ApiResponse<any>>
  {

    return this.api.get<ApiResponse<any>>(
      `${this.endpoint}/otp/${consultationId}`
    );

  }
}
