import { Routes } from '@angular/router';
import { Landing } from './modules/landing/landing';
import { authGuard } from './core/guards/auth-guard-guard';
import { beforeloginGuard } from './core/guards/beforelogin-guard';
import { RegisterPrincipleInvite } from './modules/SchoolComponents/register-principle-invite/register-principle-invite';

export const routes: Routes = [
    { path: '', component: Landing },
     // This matches your domain URL pattern: /invite?token=...
    { path: 'invite', component: RegisterPrincipleInvite },
    {
        path: 'login',
        loadComponent: () => import('./modules/auth/login/login').then(m => m.Login)
        //canActivate:[beforeloginGuard]
    },
    {
        path: 'registerSchool',
        loadComponent: () => import('./modules/SchoolComponents/school/school').then(m => m.School)
    },
    {
        path: 'verifyschoolemail',
        loadComponent: () => import('./modules/SchoolComponents/verify-school-email/verify-school-email').then(m => m.VerifySchoolEmail)
    },

    {
        path: 'verification-confirmation',
        loadComponent: () => import('./modules/SchoolComponents/verification-confirmation/verification-confirmation').then(m => m.VerificationConfirmation)
    },
    {
        path: 'org-admin',
        // 1. First verify user is authenticated, then check if their role matches the permissions
        canActivate: [authGuard], data:{roles:["SUPERADMIN","ORGSTAFF"]},// define roles here to provide which user can access this page

        loadComponent: () => import('./layout/organisation-layout/organisation-layout').then(m => m.OrganisationLayout),
        children: [
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
            {
                path: 'dashboard',
                loadComponent: () => import('./modules/admin/org-dashboard/org-dashboard').then(m => m.OrgDashboard)
            },
            {
                path: 'all-schools',
                loadComponent: () => import('./modules/SchoolComponents/all-schools/all-schools').then(m => m.AllSchools)
            }
        ]
    },
    {
        path: 'school',
        canActivate: [authGuard], data:{roles:["PRINCIPAL","SCHOOLADMIN"]},// define roles here to provide which user can access this page
        loadComponent: () => import('./layout/school-layout/school-layout').then(m => m.SchoolLayout),
        children: [
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
            {
                path:'PrincipleDashboard',
                loadComponent: () => import('./modules/dashboard/principle-dashboard/principle-dashboard').then(m => m.PrincipleDashboard)
            }
        ]
    }
];
