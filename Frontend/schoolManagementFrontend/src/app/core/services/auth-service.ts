import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { LoginRequest } from '../../../ViewModels/loginRequest';
import { Observable, tap } from 'rxjs';
import { ServiceResponse } from '../../../ViewModels/serviceResponse';
import { LoginResponse } from '../../../ViewModels/loginResponse';
import { environment } from '../../../environments/environment';
import { StorageSecurityService } from './storage-security-service';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);

  constructor(
    private securityService: StorageSecurityService,
    private router: Router
  ) { }


  login(credentials: LoginRequest): Observable<ServiceResponse<LoginResponse>> {
    return this.http.post<ServiceResponse<LoginResponse>>(`${environment.apiUrl}Auth/LoginUser`, credentials);
  }

  public setUserData(userData: any) {
    let encryptedData = this.securityService.encryptData(environment.userKey, JSON.stringify(userData));
    this.securityService.setCookie(environment.user, encryptedData, environment.CookieExpTime);
    const role = userData?.role?.toUpperCase();

    switch (role) {
      case 'SUPERADMIN':
      case 'ORGSTAFF':
        this.router.navigate(['/org-admin/dashboard']);
        break;

      case 'PRINCIPAL':
      case 'SCHOOLADMIN':
        // Replace '/school/dashboard' with the exact route path mapped to SchoolLayout in your app.routes.ts
        this.router.navigate(['/school/PrincipleDashboard']);
        break;

      default:
        this.router.navigate(['/unauthorized']); // Or your fallback route
        break;
    }


  }

  isUserLoggedIn(): boolean {
    const userData = this.securityService.getCookie(environment.user);
    return userData ? true : false;
  }

  // method to get the user role.
  getUserRole() {
    const encryptedData = this.securityService.getCookie(environment.user);
    if (encryptedData) {
      const decryptedData = this.securityService.decryptData(environment.userKey, encryptedData);
      const userData = JSON.parse(decryptedData);
      return userData.role.toUpperCase();
    }
    else {
      return null;
    }
  }

  logOut() {
    this.securityService.deleteCookie(environment.user);
    this.router.navigate(['/login']);
  }
  // method to get the access tocken
  getAccessToken() {
    const encryptedData = this.securityService.getCookie(environment.user);
    if (encryptedData) {
      const decryptedData = this.securityService.decryptData(environment.userKey, encryptedData);
      const userData = JSON.parse(decryptedData);
      return userData.accessToken;
    }
  }
  // method to get the userName 
  getUserName() {
    const encryptedData = this.securityService.getCookie(environment.user);
    if (encryptedData) {
      const decryptedData = this.securityService.decryptData(environment.userKey, encryptedData);
      const userData = JSON.parse(decryptedData);
      return userData.user.fullName;
    }
  }

}
