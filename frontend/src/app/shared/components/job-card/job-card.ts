import { Component, Input, AfterViewInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { Job } from '../../../core/models/job.models';

declare var lucide: any;

@Component({
  selector: 'app-job-card',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './job-card.html',
  styles: ``
})
export class JobCardComponent implements AfterViewInit {
  private router = inject(Router);
  @Input() job!: Job;

  ngAfterViewInit() {
    this.initIcons();
  }

  private initIcons() {
    if (typeof lucide !== 'undefined') {
      lucide.createIcons();
    }
  }

  applyForJob(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    this.router.navigate(['/jobs', this.job.slug], { queryParams: { apply: 'true' } });
  }
}
