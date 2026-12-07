import { Component, computed, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { Landing } from './modules/landing/landing';
import { LandingHeader } from './layout/landing-header/landing-header';
import { LandingFooter } from './layout/landing-footer/landing-footer';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map } from 'rxjs';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,LandingHeader,LandingFooter],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
private router = inject(Router);
  protected readonly title = signal('schoolManagementFrontend');

  // Reactively track the current URL on every completed navigation
  private currentUrl = toSignal(
    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      map(event => event.urlAfterRedirects.split('?')[0].toLowerCase())
    ),
    { initialValue: this.router.url.split('?')[0].toLowerCase() }
  );

  // Automatically recalculates whenever currentUrl changes
  isPublicPage = computed(() => {
    const publicRoutes = ['/', '/login', '/registerschool'];
    return publicRoutes.includes(this.currentUrl());
  });
}
