import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../core/services/auth-service';

@Component({
  selector: 'app-school-layout',
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './school-layout.html',
  styleUrl: './school-layout.css',
})
export class SchoolLayout {
  isSidebarCollapsed = signal<boolean>(false);
  schoolName = signal<string>('St. Xavier High School');
  staffName = signal<string>('');
  userRole = signal<string>('');

  constructor(
    private router: Router,
    private toastr: ToastrService,
    private authService: AuthService
  ) {
    this.staffName.set(this.authService.getUserName());
    this.userRole.set(this.formatRole(this.authService.getUserRole()));
  }

  private formatRole(role: string): string {
    switch (role) {
      case 'SCHOOLADMIN':
      case 'PRINCIPAL':
        return 'School Admin';
      case 'TEACHER':
        return 'Teacher';
      default:
        return 'Staff';
    }
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed.update(state => !state);
  }

  logout(): void {
    this.authService.logOut();
  }
}
