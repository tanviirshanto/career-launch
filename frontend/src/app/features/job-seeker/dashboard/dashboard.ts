import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { JobService } from '../../../core/services/job.service';
import { Application } from '../../../core/models/job.models';

declare var lucide: any;

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe],
  templateUrl: './dashboard.html',
  styles: ``
})
export class DashboardComponent implements OnInit {
  private jobService = inject(JobService);
  public authService = inject(AuthService);

  recentApplications = signal<Application[]>([]);
  recommendedJobs = signal<any[]>([]);
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.loadDashboardData();

    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 500);
  }

  loadDashboardData(): void {
    this.isLoading.set(true);

    // Load Applications
    this.jobService.getMyApplications().subscribe({
      next: (response) => {
        if (response.success) {
          this.recentApplications.set(response.data.slice(0, 5));
        }
      },
      error: (err) => {
        console.error('Error fetching applications:', err);
      }
    });

    // Load Recommended Jobs
    this.jobService.getRecommendedJobs().subscribe({
      next: (response) => {
        if (response.success) {
          this.recommendedJobs.set(response.data.slice(0, 5));
        }
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error fetching recommendations:', err);
        this.isLoading.set(false);
        this.error.set('Failed to load some dashboard data.');
      }
    });
  }
}
