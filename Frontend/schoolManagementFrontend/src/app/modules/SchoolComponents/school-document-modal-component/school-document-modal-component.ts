import { Component } from '@angular/core';
import { DocumentDialogResult, SchoolDocsForCreate } from '../../../../ViewModels/schoolDocsForCreate';
import { MatDialogRef } from '@angular/material/dialog';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-school-document-modal-component',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './school-document-modal-component.html',
  styleUrl: './school-document-modal-component.css',
})
export class SchoolDocumentModalComponent {
  document: SchoolDocsForCreate = { documentName: '', documentType: '', documentFile: null as any };

  constructor(public dialogRef: MatDialogRef<SchoolDocumentModalComponent>) {}

  onFileSelected(event: any) {
    this.document.documentFile = event.target.files[0];
  }

  save() {
    if (this.document.documentName && this.document.documentType && this.document.documentFile) {
    this.dialogRef.close({ document: this.document, keepOpen: true } as DocumentDialogResult);
  }
  }
    close() {
    this.dialogRef.close();
  }

  cancel() {
    this.dialogRef.close();
  }
}
