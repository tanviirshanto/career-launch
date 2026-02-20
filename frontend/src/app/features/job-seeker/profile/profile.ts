import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { UserService } from '../../../core/services/user.service';
import { UserProfile } from '../../../core/models/user.models';

declare var lucide: any;

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe],
  templateUrl: './profile.html',
  styles: ``
})
export class ProfileComponent implements OnInit {
  profile = signal<UserProfile | null>(null);
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);

  // Resume upload state
  isUploadingResume = signal<boolean>(false);
  uploadError = signal<string | null>(null);

  constructor(private userService: UserService) { }

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile() {
    this.isLoading.set(true);
    this.userService.getProfile().subscribe({
      next: (response) => {
        this.profile.set(response.data);
        this.isLoading.set(false);
        this.initIcons();
      },
      error: (err) => {
        console.error('Error loading profile', err);
        this.error.set('Failed to load profile');
        this.isLoading.set(false);
      }
    });
  }

  triggerResumeUpload(input: HTMLInputElement) {
    input.click();
  }

  onResumeSelected(event: Event) {
    const element = event.target as HTMLInputElement;
    const file = element.files?.[0];
    if (file) {
      this.isUploadingResume.set(true);
      this.uploadError.set(null);

      this.userService.uploadResume(file).subscribe({
        next: (response) => {
          // Update local profile with new resume URL
          this.profile.update(p => p ? { ...p, resumeUrl: response.data.resumeUrl } : null);
          this.isUploadingResume.set(false);
          // Reset input
          element.value = '';
        },
        error: (err) => {
          console.error('Resume upload error', err);
          this.uploadError.set(err.error?.message || 'Failed to upload resume');
          this.isUploadingResume.set(false);
          element.value = '';
        }
      });
    }
  }

  initIcons() {
    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 100);
  }
}
