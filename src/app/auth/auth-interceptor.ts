import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../gateway/auth';

export const authInterceptor: HttpInterceptorFn = (req, next) =>
{

  const authService = inject(AuthService);
  const token = authService.getToken();

  console.log('TOKEN:', token); // 🔥 CHECK

  if (token)
  {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(req);
};
