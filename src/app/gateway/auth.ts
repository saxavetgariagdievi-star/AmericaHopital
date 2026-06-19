import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Observable } from 'rxjs';
import { RegisterUserDto } from '../models/register.interface';
import { ApiResponse } from '../models/api-response';
import { LoginUserDto } from '../models/auth.model';
import { User } from '../models/user.model';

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
  getMe(userId: number)
  {
    return this.api.get(`auth/me?userId=${userId}`);
  }
  // ======================

  // ======================
  //verify ====
  verifyCode(email: string, code: string)
  {
    return this.api.post(
      `${this.endpoint}/verify-code`,
      { email, code }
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
  }
  isLoggedIn(): boolean
  {
    return !!this.getToken();
  }
}
