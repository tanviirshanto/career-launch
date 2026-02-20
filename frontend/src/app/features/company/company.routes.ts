import { Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard';
import { ManageJobsComponent } from './jobs/manage-jobs/manage-jobs';
import { CreateJobComponent } from './jobs/create-job/create-job';
import { ApplicantsComponent } from './applicants/applicants';

export const companyRoutes: Routes = [
    {
        path: '',
        children: [
            { path: 'dashboard', component: DashboardComponent },
            { path: 'jobs', component: ManageJobsComponent }, // /company/jobs
            { path: 'jobs/create', component: CreateJobComponent }, // /company/jobs/create
            { path: 'jobs/edit/:id', component: CreateJobComponent }, // /company/jobs/edit/:id
            { path: 'applicants', component: ApplicantsComponent }, // /company/applicants
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
        ]
    }
];
