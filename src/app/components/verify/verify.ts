import { Component } from '@angular/core';
import { AuthService } from '../../gateway/auth';
import { Router, ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-verify',
  templateUrl: './verify.html',
  standalone: true,
  imports: [CommonModule, FormsModule],
  styleUrls: ['./verify.css']
})
export class VerifyComponent
{
  email = '';
  code = '';

  loading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private auth: AuthService,
    private router: Router,
    private route: ActivatedRoute
  )
  {
    // 🔥 GET EMAIL (URL + LOCALSTORAGE fallback)
    this.route.queryParams.subscribe(params =>
    {
      const urlEmail = params['email'];
      const savedEmail = localStorage.getItem('verify_email');

      this.email = urlEmail || savedEmail || '';
    });
  }

  sendCode()
  {
    this.loading = true;

    this.auth.sendVerification(this.email).subscribe({
      next: () =>
      {
        this.loading = false;
        localStorage.setItem('verify_email', this.email);
        this.successMessage = 'Code sent to email';
      },
      error: () =>
      {
        this.loading = false;
        this.errorMessage = 'Failed to send code';
      }
    });
  }

  verifyCode()
  {
    if (!this.code)
    {
      this.errorMessage = 'Enter code';
      return;
    }

    this.loading = true;

    this.auth.verifyCode({
      email: this.email,
      code: this.code
    }).subscribe({
      next: () =>
      {
        this.loading = false;

        // 🔥 SAVE VERIFIED STATE
        localStorage.setItem('verified', 'true');

        // cleanup
        localStorage.removeItem('verify_email');

        this.router.navigate(['/patient']);
      },
      error: () =>
      {
        this.loading = false;
        this.errorMessage = 'Invalid code';
      }
    });
  }
}
