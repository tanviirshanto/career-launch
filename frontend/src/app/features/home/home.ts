import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { JobService } from '../../core/services/job.service';
import { Job, JobType, ExperienceLevel, JobSearchFilters, JobListResponse } from '../../core/models/job.models';
import { JobCardComponent } from '../../shared/components/job-card/job-card';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

declare var lucide: any;

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, JobCardComponent],
  templateUrl: './home.html',
  styleUrl: `./home.css`
})
export class HomeComponent implements OnInit {
  jobs = signal<Job[]>([]);
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);
  totalJobs = signal<number>(0);

  filterForm: FormGroup;

  // Enums for template
  JobType = JobType;
  ExperienceLevel = ExperienceLevel;

  // Convert enums to arrays for iteration
  jobTypes = Object.values(JobType);
  experienceLevels = Object.values(ExperienceLevel);

  constructor(
    private jobService: JobService,
    private fb: FormBuilder
  ) {
    this.filterForm = this.fb.group({
      search: [''],
      type: [''],
      experienceLevel: ['']
    });
  }

  ngOnInit(): void {
    this.loadJobs();

    // Debounce search input
    this.filterForm.get('search')?.valueChanges
      .pipe(
        debounceTime(500),
        distinctUntilChanged()
      )
      .subscribe(() => {
        this.loadJobs();
        this.closeDropdown();
      });

    // Listen to filter changes
    this.filterForm.get('type')?.valueChanges.subscribe(() => {
      this.loadJobs();
      this.closeDropdown();
    });
    this.filterForm.get('experienceLevel')?.valueChanges.subscribe(() => {
      this.loadJobs();
      this.closeDropdown();
    });
  }

  loadJobs() {
    this.isLoading.set(true);
    const formValues = this.filterForm.value;

    const filters: JobSearchFilters = {
      search: formValues.search || undefined,
      type: formValues.type || undefined,
      experienceLevel: formValues.experienceLevel || undefined
    };

    this.jobService.getJobs(filters).subscribe({
      next: (response: JobListResponse) => {
        this.jobs.set(response.data);
        this.totalJobs.set(response.count);
        this.isLoading.set(false);
        // Re-initialize icons after DOM update
        setTimeout(() => {
          if (typeof lucide !== 'undefined') {
            lucide.createIcons();
          }
        }, 100);
      },
      error: (err: any) => {
        console.error('Failed to load jobs', err);
        this.error.set('Failed to load jobs. Please try again later.');
        this.isLoading.set(false);
      }
    });
  }

  clearFilters() {
    this.filterForm.reset({
      search: '',
      type: '',
      experienceLevel: ''
    });
  }

  // UI helpers for dropdowns (simple toggle for now, ideally use a directive or proper component)
  activeDropdown: string | null = null;

  toggleDropdown(name: string) {
    if (this.activeDropdown === name) {
      this.activeDropdown = null;
    } else {
      this.activeDropdown = name;
    }
  }

  closeDropdown() {
    this.activeDropdown = null;
  }
}
