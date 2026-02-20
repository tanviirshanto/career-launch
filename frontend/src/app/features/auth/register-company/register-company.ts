import { Component, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { UserRole, RegisterCompanyRequest } from '../../../core/models/auth.models';

declare var lucide: any;

@Component({
  selector: 'app-register-company',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register-company.html',
  styles: ``
})
export class RegisterCompanyComponent implements AfterViewInit {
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
      companyName: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      website: ['', [Validators.required]], // Could add URL validator pattern
      industry: ['', [Validators.required]],
      companySize: [''],
      foundedYear: ['', [Validators.min(1800), Validators.max(new Date().getFullYear())]],
      location: ['', [Validators.required]],
      description: ['', [Validators.required, Validators.minLength(100)]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]],
      terms: [false, [Validators.requiredTrue]],
      verified: [false, [Validators.requiredTrue]],
      updates: [false]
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
    const { companyName, email, password } = this.registerForm.value;

    // Similar to User Register, mapping to limited RegisterRequest for now unless API is updated.
    // Ideally we send all company info here.
    const request: RegisterCompanyRequest = {
      name: companyName, // Mapping companyName to name
      email,
      password,
      role: UserRole.COMPANY
      // TODO: Send additional company fields (website, industry, etc)
    };

    this.authService.registerCompany(request).subscribe({
      next: () => {
        this.isLoading = false;
        console.log('Company Registration successful');
        this.router.navigate(['/auth/login']);
      },
      error: (err: any) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || 'Registration failed. Please try again.';
      }
    });
  }
}
