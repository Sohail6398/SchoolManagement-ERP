import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { OrgSchoolServe } from '../../../core/services/org-school-serve';
import { MatIcon } from '@angular/material/icon';

@Component({
  selector: 'app-verify-school-email',
  imports: [CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
   MatIcon],
  templateUrl: './verify-school-email.html',
  styleUrl: './verify-school-email.css',
})
export class VerifySchoolEmail {
   otpForm!: FormGroup;
  schoolEmail: string = '';
  schoolName: string = '';
  isVerifying = false;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private toastr: ToastrService,
    private schoolService: OrgSchoolServe,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.otpForm = this.fb.group({
      otp: ['', Validators.required]
    });

    // Get email from query params
    this.route.queryParams.subscribe(params => {
      this.schoolEmail = params['email'] || '';
      this.schoolName = params['schoolName'] || '';
    });
    
  }

  onVerify(): void {
    if (this.otpForm.invalid) {
      this.otpForm.markAllAsTouched();
      return;
    }

    this.isVerifying = true;
    const otpValue = this.otpForm.get('otp')?.value;

    // Call API for OTP verification
    this.schoolService.verifySchoolEmailOTP(this.schoolEmail, otpValue).subscribe({
      next: (response) => {
        this.isVerifying = false;
        if(response.isSuccess){
          this.toastr.success('Email verified successfully!', 'Success');
           this.router.navigate(
          ['/verifyschoolemail']
        );
        }
        else{
          this.toastr.error(response.message, 'Error');
        }
      },
      error: (error) => {
        this.isVerifying = false;
        this.toastr.error('Failed to verify email. Please try again later.', 'Error');
      }
    });
  }



  resendOtp(): void {
    // Call API to resend OTP
    this.toastr.info('A new OTP has been sent to your email.', 'Info');
  }

  private OTPSender(email: string, schoolName: string): void {
    // call the API to send OTP to the school email
    this.schoolService.sendOTPToSchoolEmail(this.schoolEmail, this.schoolName).subscribe({
      next: (response)=>{
        if(response.isSuccess){
          this.toastr.success('OTP has been sent to your email.', 'Success');
        }
        else
        {
          this.toastr.error(response.message, 'Error');
        }
      },
      error: (error)=>{
        this.toastr.error('Failed to send OTP. Please try again later.', 'Error');
      }
    });
  }
    
}





