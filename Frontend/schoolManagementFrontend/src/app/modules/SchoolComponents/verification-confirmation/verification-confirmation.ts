import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-verification-confirmation',
  imports: [ CommonModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule],
  templateUrl: './verification-confirmation.html',
  styleUrl: './verification-confirmation.css',
})
export class VerificationConfirmation {
  schoolEmail: string = '';

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    // Get email from query params or service
    this.route.queryParams.subscribe(params => {
      this.schoolEmail = params['email'] || '';
    });
  }
}
