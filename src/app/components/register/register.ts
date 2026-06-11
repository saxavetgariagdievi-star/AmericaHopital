import { Component } from '@angular/core';
import { AuthService } from '../../gateway/auth';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './register.html',
  styleUrls: ['./register.css']
})
export class RegisterComponent
{

  userName = '';
  email = '';
  password = '';
  role: number = 3; // Patient default

  constructor(private auth: AuthService, private router: Router) { }

  register()
  {
    const payload = {
      userName: this.userName,
      email: this.email,
      password: this.password,
      role: Number(this.role)
    };

    this.auth.register(payload).subscribe({
      next: () =>
      {
        this.router.navigate(['/login']);
      },
      error: (err) =>
      {
        console.log('REGISTER ERROR:', err);
      }
    });
  }
}
