import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/home';
import { JobDetailsComponent } from './features/job-details/job-details';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
    { path: '', component: HomeComponent },
    { path: 'jobs/:slug', component: JobDetailsComponent },
    {
        path: 'job-seeker',
        loadChildren: () => import('./features/job-seeker/job-seeker.routes').then(m => m.jobSeekerRoutes),
        canActivate: [authGuard, roleGuard],
        data: { roles: ['USER'] }
    },
    {
        path: 'company',
        loadChildren: () => import('./features/company/company.routes').then(m => m.companyRoutes),
        canActivate: [authGuard, roleGuard],
        data: { roles: ['COMPANY'] }
    },
    { path: 'auth', loadChildren: () => import('./features/auth/auth.routes').then(m => m.authRoutes) }
];
