import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormArray } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { CompanyService } from '../../../../core/services/company.service';
import { JobService } from '../../../../core/services/job.service';

declare var lucide: any;

@Component({
  selector: 'app-create-job',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './create-job.html',
  styles: ``
})
export class CreateJobComponent implements OnInit {
  jobForm: FormGroup;
  isEditMode = signal<boolean>(false);
  jobId: string | null = null;
  isSubmitting = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private jobService: JobService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.jobForm = this.fb.group({
      title: ['', Validators.required],
      type: ['', Validators.required],
      workMode: ['', Validators.required], // Mapped to 'remote' specific values later if needed? Or API supports string
      category: ['', Validators.required],
      experienceLevel: ['', Validators.required],
      location: ['', Validators.required],
      salaryMin: [null],
      salaryMax: [null],
      salaryPeriod: ['yearly'],
      description: ['', Validators.required],
      requirements: [''],
      benefits: [''],
      skills: [[]],
      vacancies: [1, [Validators.min(1)]],
      deadline: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.jobId = id;
      this.loadJob(id);
    }

    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 100);
  }

  loadJob(id: string) {
    this.jobService.getJobBySlug(id).subscribe({ // Assuming ID works for getJobBySlug or we need a specific getById
      next: (response) => {
        if (response.data) {
          const job = response.data;
          this.jobForm.patchValue({
            title: job.title,
            type: job.type,
            // workMode: job.workMode, // Check model - assuming not in model yet, maybe map to location or description
            category: job.category,
            experienceLevel: job.experienceLevel,
            location: job.location,
            salaryMin: job.salaryMin,
            salaryMax: job.salaryMax,
            // salaryPeriod: job.salary?.currency, // Adjust
            description: job.description,
            requirements: job.requirements,
            // benefits
            skills: job.skills
          });
        }
      },
      error: (err) => console.error(err)
    });
  }

  // Helper getters
  get skills(): string[] {
    return this.jobForm.get('skills')?.value || [];
  }

  addSkill(skillInput: HTMLInputElement) {
    const skill = skillInput.value.trim();
    if (skill && !this.skills.includes(skill)) {
      const currentSkills = this.skills;
      this.jobForm.patchValue({ skills: [...currentSkills, skill] });
      skillInput.value = '';
    }
  }

  removeSkill(skill: string) {
    const currentSkills = this.skills.filter(s => s !== skill);
    this.jobForm.patchValue({ skills: currentSkills });
  }

  onSubmit() {
    if (this.jobForm.invalid) {
      return;
    }

    this.isSubmitting.set(true);
    this.error.set(null);
    const formVal = this.jobForm.getRawValue();

    // Prepare payload
    // Map implementation-specific fields to API model
    const payload: any = {
      title: formVal.title,
      type: formVal.type,
      category: formVal.category,
      experienceLevel: formVal.experienceLevel,
      location: formVal.location,
      salaryMin: formVal.salaryMin,
      salaryMax: formVal.salaryMax,
      description: formVal.description,
      requirements: formVal.requirements,
      skills: formVal.skills,
      // Add other fields as per model
    };

    if (this.isEditMode() && this.jobId) {
      this.companyService.updateJob(this.jobId, payload).subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.router.navigate(['/company/jobs']);
        },
        error: (err) => {
          this.error.set('Failed to update job');
          this.isSubmitting.set(false);
        }
      });
    } else {
      this.companyService.postJob(payload).subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.router.navigate(['/company/jobs']);
        },
        error: (err) => {
          this.error.set('Failed to post job');
          this.isSubmitting.set(false);
        }
      });
    }
  }
}
