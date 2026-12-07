import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { DocumentDialogResult, SchoolDocsForCreate } from '../../../../ViewModels/schoolDocsForCreate';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { SchoolDocumentModalComponent } from '../school-document-modal-component/school-document-modal-component';
import { ToastrService } from 'ngx-toastr';
import { AddSchoolViewModel } from '../../../../ViewModels/AddSchoolViewModel';
import { OrgSchoolServe } from '../../../core/services/org-school-serve';
import { Router } from '@angular/router';

@Component({
  selector: 'app-school',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './school.html',
  styleUrl: './school.css',
})
export class School implements OnInit {
  registrationForm!: FormGroup;
  logoFile: File | null = null;
  schoolDocuments: SchoolDocsForCreate[] = [];
  isSubmitting = false;
  submitMessage = '';
  isSuccess = false;
  private dialog = inject(MatDialog);
  // school document type list
  requiredDocumentTypes = [
    'Affiliation Certificate',
    'Recognition Letter',
    'Accreditation Certificate',
    'Tax Document'
  ];
  constructor(private fb: FormBuilder, private toastr: ToastrService, private schoolService: OrgSchoolServe,
    private router: Router) { }
  ngOnInit(): void {
    this.registrationForm = this.fb.group({
      SchoolName: ['', Validators.required],
      SchoolType: ['', Validators.required],
      SchoolCategory: ['', Validators.required],
      SchoolNumber: ['', Validators.required],
      RegistrationNumber: ['', Validators.required],
      EducationBoard: ['', Validators.required],
      EstablishedDate: ['', Validators.required],
      AddressLine1: ['', Validators.required],
      AddressLine2: ['', Validators.required],
      City: ['', Validators.required],
      State: ['', Validators.required],
      PostalCode: ['', [Validators.required, Validators.pattern('^[0-9]{5,6}$')]],
      Country: ['', Validators.required],
      Email: ['', [Validators.required, Validators.email]],
      PhoneNumber: ['', Validators.required],
      AlternatePhoneNumber: ['', Validators.required],
      FaxNumber: ['', Validators.required],
      GSTNumber: ['', Validators.required],
      PANNumber: ['', Validators.required]
    });
  }

  onLogoSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.logoFile = file;
    }
  }

  openDocumentModal(): void {
    const dialogRef = this.dialog.open(SchoolDocumentModalComponent, { width: '500px' });
     dialogRef.afterClosed().subscribe((result: DocumentDialogResult) => {
    if (result?.document) {
      this.schoolDocuments.push(result.document);

      if (result.keepOpen) {
        this.openDocumentModal();
      }
    }
  })
}


  onSubmit(): void {
  // 1. Form Validation Check
  if (this.registrationForm.invalid || !this.logoFile) {
    this.registrationForm.markAllAsTouched();
    if (!this.logoFile) {
      this.toastr.warning('Please select a School Logo.', "Warning");
    }
    return;
  }
  
  // 2. Document Collection Validation
  if (!this.hasAllRequiredDocuments()) {
    this.toastr.warning('Missing required documents. Please ensure you upload all of the following', "Warning");
    return;
  }

  this.isSubmitting = true;
  this.submitMessage = '';
  
  // 3. Construct FormData instead of JSON payload object
  const formValue = this.registrationForm.value;
  const formData = new FormData();

  // Append individual primitive form fields
  formData.append('schoolName', formValue.SchoolName || '');
  formData.append('addressLine1', formValue.AddressLine1 || '');
  formData.append('addressLine2', formValue.AddressLine2 || '');
  formData.append('city', formValue.City || '');
  formData.append('state', formValue.State || '');
  formData.append('postalCode', formValue.PostalCode || '');
  formData.append('country', formValue.Country || '');
  formData.append('phoneNumber', formValue.PhoneNumber || '');
  formData.append('faxNumber', formValue.FaxNumber || '');
  formData.append('alternatePhoneNumber', formValue.AlternatePhoneNumber || '');
  formData.append('email', formValue.Email || '');
  formData.append('schoolType', formValue.SchoolType || '');
  formData.append('schoolNumber', formValue.SchoolNumber || '');
  formData.append('registrationNumber', formValue.RegistrationNumber || '');
  formData.append('educationBoard', formValue.EducationBoard || '');
  formData.append('schoolCategory', formValue.SchoolCategory || '');
  formData.append('gstNumber', formValue.GSTNumber || '');
  formData.append('panNumber', formValue.PANNumber || '');

  if (formValue.EstablishedDate) {
    formData.append('establishedDate', new Date(formValue.EstablishedDate).toISOString());
  }

  // Append single file property (must match 'SchoolLogo' case-sensitivities if configured stringently)
  if (this.logoFile) {
    formData.append('schoolLogo', this.logoFile);
  }

  // Append complex arrays/lists utilizing standard multi-part indexing syntax
  if (this.schoolDocuments && this.schoolDocuments.length > 0) {
    this.schoolDocuments.forEach((doc, index) => {
      formData.append(`schoolDocuments[${index}].documentName`, doc.documentName);
      formData.append(`schoolDocuments[${index}].documentType`, doc.documentType);
      if (doc.documentFile) {
        formData.append(`schoolDocuments[${index}].documentFile`, doc.documentFile);
      }
    });
  }

  // 4. Send FormData structure through the updated service call
  this.schoolService.registerSchool(formData).subscribe({
    next: (response) => {
      this.isSubmitting = false;
      if (response.isSuccess) {
        this.toastr.success('School registered successfully!', 'Success');
        
        const schoolEmail = formValue.Email;
        const schoolName = formValue.SchoolName;
        
        this.router.navigate(
          ['/verifyschoolemail'],
          { queryParams: { email: schoolEmail, schoolName: schoolName } }
        );
        
        // Reset component state immediately upon success
        this.registrationForm.reset();
        this.logoFile = null;
        this.schoolDocuments = [];
        this.submitMessage = 'Form data captured and logged successfully!';
        this.isSuccess = true;
      } else {
        this.toastr.error(response.message || 'Registration failed.', 'Error');
      }
    },
    error: (err) => {
      this.isSubmitting = false;
      this.toastr.error('An error occurred during registration. Please try again.', 'Error');
    }
  });
}

  // function to check all required document types are uploaded
  hasAllRequiredDocuments(): boolean {
    const uploadedTypes = this.schoolDocuments.map(doc => doc.documentType);
    return this.requiredDocumentTypes.every(type => uploadedTypes.includes(type));
  }
}
