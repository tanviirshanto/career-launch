import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CompanyService } from '../../../../core/services/company.service';
import { Job, JobListResponse } from '../../../../core/models/job.models';

declare var lucide: any;

@Component({
  selector: 'app-manage-jobs',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe],
  templateUrl: './manage-jobs.html',
  styles: ``
})
export class ManageJobsComponent implements OnInit {
  jobs = signal<Job[]>([]);
  isLoading = signal<boolean>(true);

  // Mock data for initial display if API is empty or fails
  mockJobs: any[] = [
    {
      id: '1',
      title: 'Senior Full Stack Developer',
      location: 'San Francisco, CA',
      type: 'Full-time',
      status: 'Active',
      applicantsCount: 24,
      createdAt: new Date(Date.now() - 2 * 24 * 60 * 60 * 1000),
      expiresAt: new Date(Date.now() + 28 * 24 * 60 * 60 * 1000)
    },
    {
      id: '2',
      title: 'Frontend Developer',
      location: 'Remote',
      type: 'Full-time',
      status: 'Active',
      applicantsCount: 18,
      createdAt: new Date(Date.now() - 5 * 24 * 60 * 60 * 1000),
      expiresAt: new Date(Date.now() + 25 * 24 * 60 * 60 * 1000)
    }
  ];

  constructor(private companyService: CompanyService) { }

  ngOnInit(): void {
    this.loadJobs();
    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 100);
  }

  loadJobs() {
    this.isLoading.set(true);
    this.companyService.getCompanyJobs().subscribe({
      next: (response: JobListResponse) => {
        if (response.data && response.data.length > 0) {
          this.jobs.set(response.data);
        } else {
          this.jobs.set([]);
        }
        this.isLoading.set(false);
        setTimeout(() => lucide?.createIcons(), 0);
      },
      error: (err: any) => {
        console.error('Error fetching jobs', err);
        this.isLoading.set(false);
        setTimeout(() => lucide?.createIcons(), 0);
      }
    });
  }

  deleteJob(jobId: string) {
    if (confirm('Are you sure you want to delete this job?')) {
      this.companyService.deleteJob(jobId).subscribe({
        next: () => {
          this.jobs.update(jobs => jobs.filter(j => j.id !== jobId));
          alert('Job deleted successfully');
        },
        error: (err) => {
          console.error('Error deleting job', err);
          alert('Failed to delete job');
        }
      });
    }
  }

  getStatusBadgeClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active': return 'badge badge-success';
      case 'closed': return 'badge badge-secondary opacity-60'; // or distinct style
      case 'draft': return 'badge badge-info';
      default: return 'badge badge-outline';
    }
  }
}
