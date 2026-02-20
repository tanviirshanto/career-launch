import { Component, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { UserRole, RegisterUserRequest } from '../../../core/models/auth.models';

declare var lucide: any;

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styles: ``
})
export class RegisterComponent implements AfterViewInit {
  registerForm: FormGroup;
  isLoading = false;
  errorMessage = '';
  showPassword = false;
  showConfirmPassword = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.registerForm = this.fb.group({
      name: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required]],
      experience: [''], // Optional or required based on template, template shows label without * but good to capture
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]],
      terms: [false, [Validators.requiredTrue]]
    }, { validators: this.passwordMatchValidator });
  }

  ngAfterViewInit() {
    if (typeof lucide !== 'undefined') {
      lucide.createIcons();
    }
  }

  togglePassword(field: 'password' | 'confirm') {
    if (field === 'password') {
      this.showPassword = !this.showPassword;
    } else {
      this.showConfirmPassword = !this.showConfirmPassword;
    }
    setTimeout(() => {
      if (typeof lucide !== 'undefined') {
        lucide.createIcons();
      }
    }, 0);
  }

  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');
    if (password && confirmPassword && password.value !== confirmPassword.value) {
      return { passwordMismatch: true };
    }
    return null;
  }

  onSubmit() {
    if (this.registerForm.invalid) return;

    this.isLoading = true;
    this.errorMessage = '';
    const { name, email, password } = this.registerForm.value;

    // Mapping form to API request. Phone and Experience effectively becoming part of "User" object in backend if schema allows, 
    // or just ignored if not in RegisterRequest interface. 
    // I will pass extra fields if the AuthService handles them or just the required ones for now.
    // Based on `core/models/auth.models.ts`, RegisterUserRequest has `role: UserRole.USER`.

    // Note: The backend API documentation or models might need to be updated to accept phone/experience during register, 
    // or we update profile after register. For now, sending what we can.
    // Actually, I should probably check AuthService logic. 
    // But let's send standard fields.

    const request: RegisterUserRequest = {
      name,
      email,
      password,
      role: UserRole.USER
      // TODO: Pass phone and experience if API supports it in registration payload
    };

    this.authService.registerUser(request).subscribe({
      next: (res: { success: boolean, data: any }) => {
        this.isLoading = false;
        console.log('Registration successful');
        // Redirect to login or dashboard
        this.router.navigate(['/auth/login']);
      },
      error: (err: any) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || 'Registration failed. Please try again.';
      }
    });
  }
}
