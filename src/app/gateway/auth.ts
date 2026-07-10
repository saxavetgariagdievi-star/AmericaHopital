import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { RegisterUserDto } from '../models/register.interface';
import { ApiResponse } from '../models/api-response';
import { LoginUserDto } from '../models/auth.model';
import { User } from '../models/user.model';
import { SendVerificationResponseDto, VerifyCodeDto } from '../models/verification.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService
{

  private endpoint = 'auth';

  constructor(private api: ApiService) { }

  // ======================
  // REGISTER
  // ======================
  register(dto: RegisterUserDto): Observable<ApiResponse<any>>
  {
    return this.api.post<ApiResponse<any>>(`${this.endpoint}/register`, dto);
  }

  // ======================
  // LOGIN
  // ======================
  login(dto: LoginUserDto): Observable<ApiResponse<{ token: string }>>
  {
    return this.api.post<ApiResponse<{ token: string }>>(`${this.endpoint}/login`, dto);
  }

  // ======================
  // ME
  getMe(): Observable<ApiResponse<User>>
  {
    // İnterceptor tokeni avtomatik Header-ə qoyduğu üçün bura URL-dən userId-ni sildik
    return this.api.get<ApiResponse<User>>(`${this.endpoint}/me`);
  }
  // ======================

  // ======================
  //verify ===========
  verifyCode(dto: VerifyCodeDto): Observable<ApiResponse<any>>
  {
    return this.api.post(`${this.endpoint}/verify-code`, dto);
  }

  //Verfy2==================
  sendVerification(email: string): Observable<ApiResponse<SendVerificationResponseDto>>
  {
    const encodedEmail = encodeURIComponent(email);
    return this.api.post<ApiResponse<SendVerificationResponseDto>>(
      `${this.endpoint}/send-verification?email=${encodedEmail}`,
      {}
    );
  }

  // ======================
  // TOKEN STORAGE
  // ======================
  setToken(token: string)
  {
    localStorage.setItem('token', token);
  }

  getToken()
  {
    return localStorage.getItem('token');
  }

  logout()
  {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
  }
  isLoggedIn(): boolean
  {
    return !!this.getToken();
  }
}
