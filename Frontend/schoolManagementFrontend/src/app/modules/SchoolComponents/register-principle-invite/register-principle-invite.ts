import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { OrgSchoolServe } from '../../../core/services/org-school-serve';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-register-principle-invite',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './register-principle-invite.html',
  styleUrl: './register-principle-invite.css',
})
export class RegisterPrincipleInvite {
  registerForm!: FormGroup;
  token: string | null = null;

  // State management flags
  isValidatingToken = true;
  isTokenValid = false;
  isSubmitting = false;
  tokenValidationError = '';

  constructor(
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private schoolService: OrgSchoolServe,
    private toastr: ToastrService,
    private router: Router
  ) { }

  ngOnInit(): void {
    // 1. Instantly pull the plaintext token parameter from the browser URL search parameters
    this.token = this.route.snapshot.queryParamMap.get('token');

    if (!this.token) {
      this.toastr.error('Access Denied. Invitation token link is missing.', 'Error');
      this.router.navigate(['/login']);
      return;
    }

    // 2. Form control blueprint tracking layout
    this.initForm();
  }

  initForm(): void {
    this.registerForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.maxLength(100)]],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', [Validators.required, Validators.pattern('^[0-9]{10,12}$')]],
      address: ['', [Validators.required]],
      gender: ['', [Validators.required]],
      fatherName: ['', [Validators.required]],
      aadharNumber: ['', [Validators.required, Validators.pattern('^[0-9]{12}$')]],
      dateOfBirth: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]]
    }, { validators: this.passwordMatchValidator });
  }

  passwordMatchValidator(form: FormGroup) {
    const password = form.get('password')?.value;
    const confirmPassword = form.get('confirmPassword')?.value;
    return password === confirmPassword ? null : { mismatch: true };
  }

  onSubmit(): void {
    if (this.registerForm.invalid || !this.token) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;

    // 3. Flatten values and attach token tracking parameter directly into payload
    const registrationPayload = {
      token: this.token,
      ...this.registerForm.value
    };

    this.schoolService.registerPrincipal(registrationPayload).subscribe({
      next: (response) => {
        if (response.isSuccess) {
          this.toastr.success(response.message || 'Registration complete!', 'Success');
          this.router.navigate(['/login']);
        } else {
          this.toastr.warning(response.message || 'Registration failed.', 'Warning');
          this.isSubmitting = false;
        }
      },
      error: (err) => {
        const errorMsg = err.error?.message || 'An error occurred during verification processing pipelines.';
        this.toastr.error(errorMsg, 'Error');
        this.isSubmitting = false;
      }
    });
  }
}
