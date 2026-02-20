import { Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard';
import { ProfileComponent } from './profile/profile';
import { EditProfileComponent } from './profile/edit-profile/edit-profile';

export const jobSeekerRoutes: Routes = [
    {
        path: '',
        children: [
            { path: 'dashboard', component: DashboardComponent },
            { path: 'profile', component: ProfileComponent },
            { path: 'profile/edit', component: EditProfileComponent },
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
        ]
    }
];
