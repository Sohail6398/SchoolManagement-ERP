import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { ToastrService } from 'ngx-toastr';
import { OrgSchoolServe } from '../../../core/services/org-school-serve';
import { Router } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-all-schools',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './all-schools.html',
  styleUrl: './all-schools.css',
})
export class AllSchools implements OnInit {
  displayedColumns: string[] = [
    'schoolName',
    'email',
    'phoneNumber',
    'city',
    'state',
    'country',
    'schoolType',
    'schoolCategory',
    'isApproved',
    'isEmailConfirmed',
    'createdDate'
  ];
  dataSource: any[] = [];
  filterForm!: FormGroup;

  constructor(private fb: FormBuilder, private toastr: ToastrService, private schoolService: OrgSchoolServe, private router: Router) { }

  ngOnInit(): void {
    this.filterForm = this.fb.group({
      schoolName: [''],
      schoolType: [''],
      schoolCategory: [''],
      isApproved: [''],
      isEmailConfirmed: [''],
      isActive: [''],
      createdDateFrom: [''],
      createdDateTo: ['']
    })

    this.getAllSchools();
  }

  getAllSchools() {
    const filterValues = this.filterForm.value;
    this.schoolService.getAllSchools(filterValues).subscribe({
      next: (response) => {
        if (response.isSuccess) {
          this.dataSource = response.data!;
        }
      },
      error: (error) => {
        this.toastr.error('Failed to fetch schools. Please try again later.', 'Error');
      }
    })
  }

  applyFilters(): void {
    this.getAllSchools();
  }

  resetFilters(): void {
    this.filterForm.reset();
    this.getAllSchools();
  }

  // Method to invite school admin
  // Add this method to your AllSchools class implementation
sendInvitation(schoolId: string): void {
  this.schoolService.inviteSchoolAdmin(schoolId).subscribe({
    next: (response) => {
      if (response.isSuccess) {
        this.toastr.success(response.message || 'Invitation sent successfully.', 'Success');
        
        // Dynamically update data reference locally to hide the button immediately
        const targetSchool = this.dataSource.find(s => s.schoolId === schoolId);
        if (targetSchool) {
          targetSchool.isSchoolAdminCreated = true;
        }
      } else {
        this.toastr.warning(response.message || 'Could not complete invitation.', 'Warning');
      }
    },
    error: (error) => {
      const errorMsg = error.error?.message || 'Failed to dispatch invitation email.';
      this.toastr.error(errorMsg, 'Error');
    }
  });
}

}
