import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormArray } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UserService } from '../../../../core/services/user.service';
import { UserProfile } from '../../../../core/models/user.models';

declare var lucide: any;

@Component({
  selector: 'app-edit-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './edit-profile.html',
  styles: ``
})
export class EditProfileComponent implements OnInit {
  profileForm: FormGroup;
  isLoading = signal<boolean>(true);
  isSaving = signal<boolean>(false);
  error = signal<string | null>(null);

  // Skills management
  newSkill = signal<string>('');

  constructor(
    private fb: FormBuilder,
    private userService: UserService,
    private router: Router,
    private location: Location
  ) {
    this.profileForm = this.fb.group({
      name: ['', Validators.required],
      email: [{ value: '', disabled: true }],
      phoneNumber: ['', Validators.required],
      title: [''],
      bio: [''],
      city: ['', Validators.required],
      state: ['', Validators.required],
      country: ['', Validators.required],
      zipcode: [''],
      skills: [[]],
      // Experience and Education would be FormArrays in a full implementation
      // keeping it simple for now as per requirements
    });
  }

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile() {
    this.isLoading.set(true);
    this.userService.getProfile().subscribe({
      next: (response) => {
        const profile = response.data;
        this.patchForm(profile);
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

  patchForm(profile: UserProfile) {
    // Extract location parts if stored as string, or assume separate fields if model supported it.
    // The current model has 'address' as string. I'll just put address in city for now or split it.
    // Let's assume address is "City, State, Country" for simplicity in parsing, 
    // or just bind 'address' to one field. 
    // The UI has City, State, Country. I will combine them into 'address' before saving if backend expects single string.
    // Or ideally backend should support structured address. 
    // Given the model: address?: string; I will map the 'address' field in form to it.

    // UI has separate fields, but model has one. I'll mock the split.
    const addressParts = profile.address?.split(', ') || [];

    this.profileForm.patchValue({
      name: profile.name,
      email: profile.email,
      phoneNumber: profile.phoneNumber,
      // bio: profile.bio, // Model has bio
      // title: profile.title // Model doesn't have title explicitly in UserProfile, maybe in experience?
      // Let's check UserProfile model again.
      // It has bio, skills, experience[].
    });

    if (profile.bio) this.profileForm.patchValue({ bio: profile.bio });
    if (profile.skills) this.profileForm.get('skills')?.setValue(profile.skills);

    if (addressParts.length > 0) this.profileForm.patchValue({ city: addressParts[0] });
    if (addressParts.length > 1) this.profileForm.patchValue({ state: addressParts[1] });
    if (addressParts.length > 2) this.profileForm.patchValue({ country: addressParts[2] });
  }

  addSkill() {
    const skill = this.newSkill().trim();
    if (skill) {
      const currentSkills = this.profileForm.get('skills')?.value || [];
      if (!currentSkills.includes(skill)) {
        this.profileForm.patchValue({ skills: [...currentSkills, skill] });
        this.newSkill.set('');
      }
    }
  }

  removeSkill(skillToRemove: string) {
    const currentSkills = this.profileForm.get('skills')?.value || [];
    this.profileForm.patchValue({
      skills: currentSkills.filter((s: string) => s !== skillToRemove)
    });
  }

  onSkillInputKeyup(event: KeyboardEvent) {
    if (event.key === 'Enter') {
      event.preventDefault(); // Prevent form submission
      this.addSkill();
    }
  }

  updateSkillInput(value: string) {
    this.newSkill.set(value);
  }

  onSubmit() {
    if (this.profileForm.invalid) return;

    this.isSaving.set(true);
    const formVal = this.profileForm.getRawValue();

    // Combine address
    const address = [formVal.city, formVal.state, formVal.country].filter(Boolean).join(', ');

    const updateData: Partial<UserProfile> = {
      name: formVal.name,
      phoneNumber: formVal.phoneNumber,
      bio: formVal.bio,
      address: address,
      skills: formVal.skills
    };

    this.userService.updateProfile(updateData).subscribe({
      next: (response) => {
        this.isSaving.set(false);
        this.router.navigate(['/job-seeker/profile']);
      },
      error: (err) => {
        console.error('Error updating profile', err);
        this.error.set('Failed to update profile');
        this.isSaving.set(false);
      }
    });
  }

  initIcons() {
    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 100);
  }

  goBack() {
    this.location.back();
  }
}
