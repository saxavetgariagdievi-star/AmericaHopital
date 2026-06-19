import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../gateway/auth';

@Component({
  selector: 'app-verify',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './verify.html',
  styleUrls: ['./verify.css']
})
export class VerifyComponent
{

  email: string = '';
  code: string = '';

  loading = false;
  message = '';

  constructor(private auth: AuthService) { }

  verify(): void
  {

    this.loading = true;
    this.message = '';

    this.auth.verifyCode(this.email, this.code).subscribe({
      next: () =>
      {
        this.loading = false;
        this.message = 'Verification successful ✅';
      },
      error: () =>
      {
        this.loading = false;
        this.message = 'Invalid code ❌';
      }
    });
  }
}
