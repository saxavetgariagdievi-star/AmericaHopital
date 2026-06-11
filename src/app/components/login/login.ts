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

  constructor(private auth: AuthService, private router: Router) { }

  login()
  {
    this.auth.login({
      userName: this.userName,
      password: this.password
    }).subscribe({
      next: (res: any) =>
      {

        const token = res.data.token;
        this.auth.setToken(token);

        this.router.navigate(['/dashboard']);
      },
      error: (err) =>
      {
        console.log('Login error', err);
      }
    });
  }
}
