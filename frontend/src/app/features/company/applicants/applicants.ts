import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CompanyService } from '../../../core/services/company.service';
import { Applicant, ApplicationStatus, ApplicantFilter } from '../../../core/models/company.models';
import { JobService } from '../../../core/services/job.service';
import { Job, JobListResponse } from '../../../core/models/job.models';

declare var lucide: any;

@Component({
  selector: 'app-applicants',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, DatePipe],
  templateUrl: './applicants.html',
  styles: ``
})
export class ApplicantsComponent implements OnInit {
  applicants = signal<Applicant[]>([]);
  isLoading = signal<boolean>(true);
  jobs = signal<Job[]>([]); // For job filter dropdown if implemented

  // Filters
  selectedStatus: string = '';
  selectedJobId: string = '';
  searchQuery: string = '';

  // Stats for filters (mock or derived)
  statusCounts = signal<{ [key: string]: number }>({
    'New': 0, 'Shortlisted': 0, 'Interviewed': 0, 'Rejected': 0, 'Hired': 0
  });

  constructor(
    private companyService: CompanyService,
    private jobService: JobService
  ) { }

  ngOnInit(): void {
    this.loadJobs();
    this.loadApplicants();

    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 100);
  }

  loadJobs() {
    // Get all jobs for filter
    this.companyService.getCompanyJobs().subscribe({
      next: (res: JobListResponse) => {
        this.jobs.set(res.data || []);
      },
      error: (err: any) => console.error('Error fetching jobs', err)
    });
  }

  loadApplicants() {
    this.isLoading.set(true);
    const filters: any = {};
    if (this.selectedJobId) filters.jobId = this.selectedJobId;
    if (this.selectedStatus) filters.status = this.selectedStatus;
    if (this.searchQuery) filters.search = this.searchQuery;

    this.companyService.getApplicants(filters).subscribe({
      next: (response: { success: boolean; data: Applicant[] }) => {
        const data = response.data || [];
        this.applicants.set(data);
        this.calculateStats(data); // Calculate stats based on current view or fetch separately? 
        // Better to fetch all for stats or separate endpoint. For now, derive from result if filters are strict, might be inaccurate.
        // Ideally stats should come from backend. For now, let's just count loaded...
        this.isLoading.set(false);
        setTimeout(() => lucide?.createIcons(), 0);
      },
      error: (err: any) => {
        console.error('Error fetching applicants', err);
        this.isLoading.set(false);
        this.applicants.set([]); // Fallback to empty
      }
    });
  }

  calculateStats(applicants: Applicant[]) {
    const counts: any = { 'New': 0, 'Shortlisted': 0, 'Interviewed': 0, 'Rejected': 0, 'Hired': 0 };
    applicants.forEach(app => {
      if (counts[app.status] !== undefined) {
        counts[app.status]++;
      } else {
        // Handle unknown status or map
        counts[app.status] = (counts[app.status] || 0) + 1;
      }
    });
    // This only counts currently visible applicants which depends on filters. 
    // A real app would get distinct counts from API.
    this.statusCounts.set(counts);
  }

  onFilterChange() {
    this.loadApplicants();
  }

  updateStatus(applicantId: string, status: string) {
    this.companyService.updateApplicationStatus(applicantId, status as ApplicationStatus).subscribe({
      next: () => {
        this.applicants.update(apps =>
          apps.map(app => app.id === applicantId ? { ...app, status: status as ApplicationStatus } : app)
        );
        // Recalculate stats?
      },
      error: (err: any) => console.error('Error updating status', err)
    });
  }

  getStatusBadgeClass(status: string): string {
    switch (status) {
      case 'New': return 'badge badge-info';
      case 'Shortlisted': return 'badge badge-success'; // Greenish
      case 'Interviewed': return 'badge badge-secondary'; // Purple-ish
      case 'Rejected': return 'badge badge-error text-red-600 border-red-200 bg-red-50'; // Red
      case 'Hired': return 'badge badge-success font-bold';
      default: return 'badge badge-outline';
    }
  }
}
