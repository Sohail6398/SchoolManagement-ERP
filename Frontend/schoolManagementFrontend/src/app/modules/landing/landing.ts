import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LandingHeader } from '../../layout/landing-header/landing-header';
import { LandingFooter } from '../../layout/landing-footer/landing-footer';

@Component({
  selector: 'app-landing',
  standalone:true,
  imports: [CommonModule, RouterLink],
  templateUrl: './landing.html',
  styleUrl: './landing.css',
})
export class Landing {
 features = [
    {
      icon: 'bi bi-briefcase-fill text-primary',
      title: 'Easy School Management',
      desc: 'Handle Admissions, Attendance, Timetable & More.'
    },
    {
      icon: 'bi bi-shield-shaded text-success',
      title: 'Secure & Reliable',
      desc: 'Data Protection & Multi-Tenant Architecture.'
    },
    {
      icon: 'bi bi-chat-left-heart-fill text-info',
      title: 'Connect & Communicate',
      desc: 'Engage with Parents, Teachers & Students.'
    }
  ];

  // Process workflow icons updated to matching Bootstrap Icons
  steps = [
    {
      num: '1',
      icon: 'bi bi-person-plus-fill text-primary',
      title: 'Sign Up Your School',
      desc: 'Create Your School Account'
    },
    {
      num: '2',
      icon: 'bi bi-tags-fill text-success',
      title: 'Choose Your Plan',
      desc: 'Select a Plan that Fits Your Needs'
    },
    {
      num: '3',
      icon: 'bi bi-rocket-takeoff-fill text-warning',
      title: 'Get Started',
      desc: 'Onboard & Start Managing Easily'
    }
  ];
}
