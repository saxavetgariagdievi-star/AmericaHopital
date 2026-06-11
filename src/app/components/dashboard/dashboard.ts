import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../gateway/auth';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { User } from '../../models/user.model';
import { ApiResponse } from '../../models/api-response';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  styleUrls: ['./dashboard.css'],
  templateUrl: './dashboard.html'
})
export class DashboardComponent implements OnInit
{

  user: User | null = null;

  constructor(private auth: AuthService) { }

  ngOnInit(): void
  {
    this.getMe();
  }

  getMe()
  {
    this.auth.me().subscribe({
      next: (res: ApiResponse<User>) =>
      {
        this.user = res.data;
      },
      error: (err) =>
      {
        console.log(err);
      }
    });
  }

  logout()
  {
    this.auth.logout();
    location.href = '/login';
  }
}
