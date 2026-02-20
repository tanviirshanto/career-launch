import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { CompanyService } from '../../../core/services/company.service';
import { CompanyDashboardStats, Applicant } from '../../../core/models/company.models';
import { Job, JobListResponse } from '../../../core/models/job.models';

declare var lucide: any;

@Component({
  selector: 'app-company-dashboard',
  standalone: true,
  imports: [CommonModule, DatePipe, RouterLink],
  templateUrl: './dashboard.html',
  styles: ``
})
export class DashboardComponent implements OnInit {
  private authService = inject(AuthService);
  private companyService = inject(CompanyService);

  companyName = signal<string>('Company');
  isLoading = signal<boolean>(true);

  stats = signal<CompanyDashboardStats>({
    activeJobs: 0,
    totalApplicants: 0,
    pendingReviews: 0,
    shortLists: 0,
    totalJobs: 0,
    totalApplications: 0
  });

  recentJobs = signal<Job[]>([]);
  recentApplicants = signal<Applicant[]>([]);

  ngOnInit(): void {
    const user = this.authService.currentUser();
    if (user?.name) {
      this.companyName.set(user.name);
    }

    this.loadDashboardData();
  }

  loadDashboardData() {
    this.isLoading.set(true);

    // ForkJoin or multiple subscriptions. Let's do simple multiple for now.
    this.companyService.getDashboardStats().subscribe({
      next: (res: { success: boolean; data: CompanyDashboardStats }) => this.stats.set(res.data),
      error: (err: any) => console.error('Error fetching stats', err)
    });

    this.companyService.getCompanyJobs({ limit: 5 }).subscribe({
      next: (res: JobListResponse) => this.recentJobs.set(res.data),
      error: (err: any) => console.error('Error fetching recent jobs', err)
    });

    this.companyService.getApplicants({ limit: 5 }).subscribe({
      next: (res: { success: boolean; data: Applicant[] }) => {
        this.recentApplicants.set(res.data);
        this.isLoading.set(false);
        this.initIcons();
      },
      error: (err: any) => {
        console.error('Error fetching recent applicants', err);
        this.isLoading.set(false);
      }
    });
  }

  private initIcons() {
    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 100);
  }
}
