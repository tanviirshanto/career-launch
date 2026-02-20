import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, BehaviorSubject } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthResponse, LoginRequest, RegisterUserRequest, RegisterCompanyRequest, User, UserRole } from '../models/auth.models';
import { Router } from '@angular/router';

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private apiUrl = environment.apiBaseUrl;
    private tokenKey = 'auth_token';
    private userKey = 'auth_user';

    // Using signals for reactive state
    private currentUserSignal = signal<User | null>(this.getUserFromStorage());
    readonly currentUser = this.currentUserSignal.asReadonly();
    readonly isAuthenticated = computed(() => !!this.currentUserSignal());
    readonly isCompany = computed(() => this.currentUserSignal()?.role === UserRole.COMPANY);
    readonly isJobSeeker = computed(() => this.currentUserSignal()?.role === UserRole.USER);

    constructor(private http: HttpClient, private router: Router) { }

    login(credentials: LoginRequest): Observable<AuthResponse> {
        return this.http.post<AuthResponse>(`${this.apiUrl}/auth/login`, credentials).pipe(
            tap(response => {
                if (response.success && response.token) {
                    this.setSession(response);
                    this.redirectUser(response.data.role);
                }
            })
        );
    }

    registerUser(data: RegisterUserRequest): Observable<AuthResponse> {
        return this.http.post<AuthResponse>(`${this.apiUrl}/auth/register/user`, data).pipe(
            tap(response => {
                if (response.success && response.token) {
                    this.setSession(response);
                    this.redirectUser(UserRole.USER);
                }
            })
        );
    }

    registerCompany(data: RegisterCompanyRequest): Observable<AuthResponse> {
        return this.http.post<AuthResponse>(`${this.apiUrl}/auth/register/company`, data).pipe(
            tap(response => {
                if (response.success && response.token) {
                    this.setSession(response);
                    this.redirectUser(UserRole.COMPANY);
                }
            })
        );
    }

    logout(): void {
        localStorage.removeItem(this.tokenKey);
        localStorage.removeItem(this.userKey);
        this.currentUserSignal.set(null);
        this.router.navigate(['/auth/login']);
    }

    getToken(): string | null {
        return localStorage.getItem(this.tokenKey);
    }

    private setSession(authResult: AuthResponse): void {
        localStorage.setItem(this.tokenKey, authResult.token);
        localStorage.setItem(this.userKey, JSON.stringify(authResult.data));
        this.currentUserSignal.set(authResult.data);
    }

    private getUserFromStorage(): User | null {
        const userStr = localStorage.getItem(this.userKey);
        return userStr ? JSON.parse(userStr) : null;
    }

    private redirectUser(role: UserRole): void {
        if (role === UserRole.COMPANY) {
            this.router.navigate(['/company/dashboard']);
        } else {
            this.router.navigate(['/job-seeker/dashboard']);
        }
    }
}
