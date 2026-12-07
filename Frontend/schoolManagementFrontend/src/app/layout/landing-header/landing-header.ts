import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-landing-header',
  imports: [CommonModule, RouterLink],
  templateUrl: './landing-header.html',
  styleUrl: './landing-header.css',
})
export class LandingHeader {
  navLinks = [
{ label: 'Home', path: '/', fragment: undefined }, // Changed from null to undefined
  { label: 'Features', path: '/', fragment: 'features' },
  { label: 'Pricing', path: '/', fragment: 'pricing' },
  { label: 'About', path: '/', fragment: 'about' }
  ];
}
