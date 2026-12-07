import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth-service';
import { ActivatedRoute, Router } from '@angular/router';
import { LoginRequest } from '../../../../ViewModels/loginRequest';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private toastr = inject(ToastrService)
  private route = inject(ActivatedRoute);
  loginForm: FormGroup;
  errorMessage = '';
  isSubmitting = false;

  constructor() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      rememberMe: [true]
    });
  }

  onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    this.isSubmitting = true;
    this.errorMessage = '';

    const loginPayload: LoginRequest = {
      userName: this.loginForm.value.email,
      password: this.loginForm.value.password,
      rememberMe: this.loginForm.value.rememberMe
    };

    this.authService.login(loginPayload).subscribe({
      next: (response) => {
        this.isSubmitting = false;

        if (response.isSuccess && response.data) {
          this.toastr.success(response.message, "Success");
          console.log('Login successful:', response);
          this.authService.setUserData(response.data);
        }
        else {
          this.toastr.warning(response.message, "Failed");
        }
      },
      error: (error) => {
        this.isSubmitting = false;
        this.errorMessage = error.error?.message || 'A transmission or validation failure occurred on the server.';
        console.error('API Error context tracking data:', error);
      }
    });
  }
}
