import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-doctor',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './doctor.html',
  styleUrls: ['./doctor.css']
})
export class DoctorComponent implements OnInit
{

  user: any;

  constructor(private router: Router) { }

  ngOnInit(): void
  {

    const userData = localStorage.getItem('user');

    if (!userData)
    {
      this.router.navigate(['/login']);
      return;
    }

    this.user = JSON.parse(userData);

    // 🔥 ROLE CHECK
    if (this.user.role !== 2)
    {
      this.router.navigate(['/']);
    }
  }
}
