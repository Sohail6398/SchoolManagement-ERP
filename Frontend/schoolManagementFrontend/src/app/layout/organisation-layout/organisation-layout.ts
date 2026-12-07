import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../core/services/auth-service';

@Component({
  selector: 'app-organisation-layout',
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './organisation-layout.html',
  styleUrl: './organisation-layout.css',
})
export class OrganisationLayout {
  constructor(private router: Router, private toastr: ToastrService, private authService: AuthService) {
    this.adminName.set(this.authService.getUserName());
    this.userRole.set(this.authService.getUserRole()==='SUPERADMIN'?'Super Admin':'User')
  }

  isSidebarCollapsed = signal<boolean>(false);
  orgName = signal<string>('Global Education Trust');
  adminName = signal<string>('');
  userRole = signal<string>('');


  toggleSidebar(): void {
    this.isSidebarCollapsed.update(state => !state);
  }

  logout(): void {
    this.authService.logOut()
  }

}
