import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { AddSchoolViewModel } from '../../../ViewModels/AddSchoolViewModel';
import { Observable } from 'rxjs';
import { ServiceResponse } from '../../../ViewModels/serviceResponse';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class OrgSchoolServe {
  private http = inject(HttpClient);
  // Service method to register the schools.
  registerSchool(schoolData: FormData): Observable<ServiceResponse<boolean>> {
    return this.http.post<ServiceResponse<boolean>>(`${environment.apiUrl}School/RegisterSchool`, schoolData);
  }

  sendOTPToSchoolEmail(schoolEmail: string, schoolName: string): Observable<ServiceResponse<boolean>> {
    const request = {
      email: schoolEmail,
      schoolName: schoolName
    };
    return this.http.post<ServiceResponse<boolean>>(`${environment.apiUrl}School/SendEmailOTP`, request);
  }

  // service method to verify the OTP entered by the school.
  verifySchoolEmailOTP(schoolEmail: string, otp: string): Observable<ServiceResponse<boolean>> {
    const request = {
      email: schoolEmail,
      otp: otp
    };
    return this.http.post<ServiceResponse<boolean>>(`${environment.apiUrl}School/ConfirmOTP`, request);
  }

  // service method to get all schools with optional filters.
  getAllSchools(filters: any): Observable<ServiceResponse<any[]>> {
    // Create a clean payload object
    const cleanedFilters: any = {};

    // Loop through form keys and only add values that aren't empty strings, null, or undefined
    Object.keys(filters).forEach(key => {
      const value = filters[key];
      if (value !== '' && value !== null && value !== undefined) {
        cleanedFilters[key] = value;
      }
    });

    // Send the cleaned object as the POST body
    return this.http.post<ServiceResponse<any[]>>(`${environment.apiUrl}School/GetAllSchools`, cleanedFilters);
  }

  // send invitation email to the school with a link to register.
  // Add this method inside your OrgSchoolServe class
  inviteSchoolAdmin(schoolId: string): Observable<any> {
    return this.http.post<any>(`${environment.apiUrl}School/${schoolId}/InviteAdmin`, {});
  }

  // Service method to register the principal using the token and form data.
  registerPrincipal(model: any): Observable<any> {
    return this.http.post<any>(`${environment.apiUrl}School/register-admin`, model);
  }

}
