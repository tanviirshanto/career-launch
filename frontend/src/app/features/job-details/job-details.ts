import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe, CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { JobService } from '../../core/services/job.service';
import { AuthService } from '../../core/auth/auth.service';
import { Job, JobDetailsResponse, RelatedJobsResponse, ApplyJobResponse } from '../../core/models/job.models';
import { Meta, Title } from '@angular/platform-browser';

declare var lucide: any;

@Component({
  selector: 'app-job-details',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, CurrencyPipe, ReactiveFormsModule],
  templateUrl: './job-details.html',
  styles: ``
})
export class JobDetailsComponent implements OnInit {
  job = signal<Job | null>(null);
  relatedJobs = signal<Job[]>([]);
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);

  // Apply Flow
  isApplying = signal<boolean>(false);
  isSubmitting = signal<boolean>(false);
  applySuccess = signal<string | null>(null);
  applyError = signal<string | null>(null);
  applyForm: FormGroup;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private jobService: JobService,
    public authService: AuthService,
    private titleService: Title,
    private metaService: Meta,
    private fb: FormBuilder
  ) {
    this.applyForm = this.fb.group({
      coverLetter: ['', [Validators.required, Validators.minLength(50)]]
    });
  }

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const slug = params.get('slug');
      if (slug) {
        this.loadJobDetails(slug);
      } else {
        this.error.set('Job not found');
        this.isLoading.set(false);
      }
    });

    // Handle auto-apply from home page
    this.route.queryParamMap.subscribe(queryParams => {
      if (queryParams.get('apply') === 'true') {
        // Wait for job to load before initiating apply
        const checkJobInterval = setInterval(() => {
          if (this.job() && !this.isLoading()) {
            this.initiateApply();
            clearInterval(checkJobInterval);
          }
        }, 100);

        // Safety timeout
        setTimeout(() => clearInterval(checkJobInterval), 5000);
      }
    });
  }

  loadJobDetails(slug: string) {
    this.isLoading.set(true);
    this.error.set(null);

    this.jobService.getJobBySlug(slug).subscribe({
      next: (response: JobDetailsResponse) => {
        const jobData = response.data;
        this.job.set(jobData);

        // SEO Updates
        const companyName = jobData.company?.name || jobData.companyName || 'Company';
        this.titleService.setTitle(`${jobData.title} at ${companyName} - CareerLaunch`);
        this.metaService.updateTag({ name: 'description', content: `Apply for ${jobData.title} at ${companyName}. ${jobData.location}.` });

        // Load related jobs
        this.loadRelatedJobs(jobData.id);

        this.isLoading.set(false);
        this.initIcons();
      },
      error: (err: any) => {
        console.error('Error loading job details', err);
        this.error.set('Job not found or failed to load.');
        this.isLoading.set(false);
      }
    });
  }

  loadRelatedJobs(jobId: string) {
    this.jobService.getRelatedJobs(jobId).subscribe({
      next: (response: RelatedJobsResponse) => {
        this.relatedJobs.set(response.data);
        this.initIcons();
      },
      error: (err: any) => console.error('Error loading related jobs', err)
    });
  }

  initIcons() {
    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 100);
  }

  // Apply Actions
  initiateApply() {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/auth/login'], { queryParams: { returnUrl: this.router.url } });
      return;
    }

    if (!this.authService.isJobSeeker()) {
      alert('Only job seekers can apply for jobs.');
      return;
    }

    this.isApplying.set(true);
    this.applySuccess.set(null);
    this.applyError.set(null);
    this.applyForm.reset();

    // Initialize icons in the modal
    this.initIcons();
  }

  closeApplyModal() {
    if (!this.isSubmitting()) {
      this.isApplying.set(false);
    }
  }

  submitApplication() {
    if (this.applyForm.invalid || !this.job()) return;

    this.isSubmitting.set(true);
    this.applyError.set(null);

    const jobId = this.job()!.id;
    const request = {
      coverLetter: this.applyForm.value.coverLetter
    };

    this.jobService.applyForJob(jobId, request).subscribe({
      next: (response: ApplyJobResponse) => {
        this.isSubmitting.set(false);
        this.applySuccess.set('Application submitted successfully!');
        setTimeout(() => {
          this.isApplying.set(false);
          this.applySuccess.set(null);
        }, 2000);
      },
      error: (err: any) => {
        console.error('Apply error', err);
        this.isSubmitting.set(false);
        this.applyError.set(err.error?.message || 'Failed to submit application. Please try again.');
      }
    });
  }
}
