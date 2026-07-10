import { Component } from '@angular/core';
import { AuthService } from '../../gateway/auth';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  templateUrl: './login.html',
  styleUrl: './login.css',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink]
})
export class LoginComponent
{
  userName = '';
  password = '';
  loading = false;
  errorMessage = '';

  constructor(
    private auth: AuthService,
    private router: Router
  ) { }

  login()
  {
    this.loading = true;
    this.errorMessage = '';

    this.auth.login({
      userName: this.userName,
      password: this.password
    }).subscribe({
      next: (res: any) =>
      {
        console.log('LOGIN RESPONSE:', res);

        // 🔥 QEYD: Əgər token birbaşa res.data.token yox, sənin local loqundakı kimi 
        // res.message="Succsess" ilə bərabər gələn ayrı bir sahədirsə, 
        // buradakı yoxlamanı res.status olaraq sadələşdirdik.
        if (res?.status)
        {
          // Əgər token res.data.token daxilində deyilsə, alternativ olaraq res.token yoxlayırıq
          const token = res.data?.token || res.token;

          // 🔥 DƏQİQ ROL YOXLANMASI: Loqdakı data.role strukturuna uyğunlaşdırıldı
          const role = res.data?.role !== undefined ? res.data.role : res.data?.userRole;

          if (!token)
          {
            console.error('XƏTA: Server token qaytarmadı!');
            this.errorMessage = 'Token tapılmadı.';
            this.loading = false;
            return;
          }

          // 1. TOKEN VƏ ROLU YADDAŞA YAZIRIQ
          this.auth.setToken(token);

          if (role !== undefined && role !== null)
          {
            localStorage.setItem('role', role.toString());
          }

          // Dashboard-da məlumatların düzgün oxunması üçün bütün user obyektini də yaddaşda saxlayırıq
          localStorage.setItem('user', JSON.stringify(res.data));

          console.log('TOKEN VƏ USER YADDAŞA YAZILDI:', token);

          // 2. ROLA UYGUN AĞILLI YÖNLƏNDİRMƏ (ROLE-BASED REDIRECT)
          // Sizin backend rollarınızın nömrələrinə əsasən tənzimləyin:
          if (role === 3) 
          {
            // Əgər 3 = Patient-dirsə
            console.log('Xəstə rolu ilə giriş edildi -> /patient səhifəsinə yönləndirilir');
            this.router.navigate(['/patient']);
          }
          else if (role === 2)
          {
            // Əgər 2 = Doctor-dursa
            console.log('Həkim rolu ilə giriş edildi -> /doctor səhifəsinə yönləndirilir');
            this.router.navigate(['/doctor']);
          }
          else if (role === 1)
          {
            // Əgər 1 = Admin-dirsə (Sizin loqdakı Nino istifadəçisi kimi)
            console.log('Admin rolu ilə giriş edildi -> /homes (Dashboard) səhifəsinə yönləndirilir');
            this.router.navigate(['/homes']); // Sizin dashboard komponentindəki goDashboard() funksiyasına uyğun olaraq /homes etdik
          }
          else
          {
            // Hər hansı digər naməlum rol statusu üçün standart keçid
            console.log('Digər rol statusu -> /dashboard səhifəsinə yönləndirilir');
            this.router.navigate(['/dashboard']);
          }

        } else
        {
          this.errorMessage = res?.message || 'Login failed';
        }

        this.loading = false;
      },
      error: (err) =>
      {
        console.log('Login error', err);
        this.errorMessage = 'Server error or invalid credentials';
        this.loading = false;
      }
    });
  }

  // 🔥 DEBUG HELPER
  checkToken()
  {
    console.log('CURRENT TOKEN:', this.auth.getToken());
    console.log('CURRENT USER:', localStorage.getItem('user'));
    console.log('CURRENT ROLE:', localStorage.getItem('role'));
  }
}
