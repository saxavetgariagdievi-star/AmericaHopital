import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ApiResponse } from '../../models/api-response';
import { LabResult } from '../../models/lab-result.interface';
import { environment } from './environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ToolService
{
  private apiUrl = environment.apiUrl;
  constructor(public http: HttpClient) { }
  getAllDoctors()
  {
    return this.http.get("http://localhost:5031/api/Doctor")
  }
  getAllDepart()
  {
    return this.http.get("http://localhost:5031/api/Department")
  }
  getAllApointment()
  {
    return this.http.get("http://localhost:5031/api/Appointment");
  }
  getAllTotal(id: number)
  {
    return this.http.get(`http://localhost:5031/api/payments/invoice/${id}/total`)
  }
  getLabResultByTestId(id: number)
  {
    return this.http.get<ApiResponse<LabResult[]>>(
      `http://localhost:5031/api/lab-results/test/${id}`
    );
  }
  getUserById(id: number): Observable<any>
  {
    return this.http.get(`${this.apiUrl}/auth/me?id=${id}`);
  }
  // tool.service.ts
  deleteUser(id: number): Observable<any>
  {
    // Backend endpoint-inə uyğun olaraq URL-i tənzimlə (məsələn: /api/auth/delete/25)
    return this.http.delete(`${this.apiUrl}/auth/delete/${id}`);
  }
  getAllUsers(): Observable<any>
  {
    return this.http.get(`${this.apiUrl}/auth/all`);
  }

  getAllRoom()
  {
    return this.http.get('http://localhost:5031/api/Room');
  }
  getDoctors(page: number, pageSize: number)
  {
    return this.http.get(`${this.apiUrl}/Doctor/Page`, {
      params: {
        page: page.toString(),
        pageSize: pageSize.toString()
      }
    });
  }

  getDoctorById(id: number)
  {
    return this.http.get(`${this.apiUrl}/doctor/${id}`);
  }

  createDoctor(data: any)
  {
    return this.http.post(`${this.apiUrl}/doctor`, data);
  }

  updateDoctor(id: number, data: any)
  {
    return this.http.put(`${this.apiUrl}/doctor/${id}`, data);
  }

  deleteDoctor(id: number)
  {
    return this.http.delete(`${this.apiUrl}/doctor/${id}`);
  }
  sendDoctorVerification(email: string)
  {
    return this.http.post(
      `http://localhost:5031/api/Doctor/send-doctor-verification?email=${email}`,
      {}
    );
  }

}
