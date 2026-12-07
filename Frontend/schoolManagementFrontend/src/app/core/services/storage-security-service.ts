import { Injectable } from '@angular/core';
import { CookieService } from 'ngx-cookie-service';
import * as CryptoJS from 'crypto-js';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class StorageSecurityService { 
  menu:any = [
    {
      id:0,
      displayName:'Home',
      path:'',
      role:['USER','SUPERADMIN']
    },
      {
      id:1,
      displayName:'Dashboard',
      path:'/org-admin/dashboard',
      role:['SUPERADMIN']
    }
  ]
  constructor(private cookieService: CookieService) { }

  // set the cookie with the specified name, value, and expiration time in days
  public setCookie(key: string, value: string, expires?: number): void {
    this.cookieService.set(key, JSON.stringify(value), { expires: expires, path: '/', domain: environment.domain });
  }

  // get the value of the cookie with the specified name
  public getCookie(key: string): string | null {
    const cookieValue = this.cookieService.get(key);
    return cookieValue ? JSON.parse(cookieValue) : null;
  }

  // delete the cookie with the specified name
  deleteCookie(key: string): void {
    this.cookieService.delete(key, '/', environment.domain);
  }

  //clear all cookies
  clearAllCookies(): void {
    this.cookieService.deleteAll('/');
  }

  public encryptData(key: any, value:string): string {
    const cipherText = CryptoJS.AES.encrypt(value, key).toString();
    return cipherText;
  }

  public decryptData(key: any, cipherText: string): string {
    const bytes = CryptoJS.AES.decrypt(cipherText, key);
    const decryptedData = bytes.toString(CryptoJS.enc.Utf8);
    return decryptedData;
  }
}
