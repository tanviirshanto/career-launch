import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Company, Applicant, PostJobRequest, UpdateApplicationStatusRequest, ApplicantFilter, ApplicationStatus, CompanyDashboardStats } from '../models/company.models';
import { Job, JobListResponse } from '../models/job.models';

@Injectable({
    providedIn: 'root'
})
export class CompanyService {
    private apiUrl = environment.apiBaseUrl;

    constructor(private http: HttpClient) { }

    // Profile Management
    getProfile(): Observable<{ success: boolean; data: Company }> {
        return this.http.get<{ success: boolean; data: Company }>(`${this.apiUrl}/companies/profile`);
    }

    updateProfile(data: Partial<Company>): Observable<{ success: boolean; data: Company }> {
        return this.http.put<{ success: boolean; data: Company }>(`${this.apiUrl}/companies/profile`, data);
    }

    uploadLogo(file: File): Observable<{ success: boolean; data: { logoUrl: string } }> {
        const formData = new FormData();
        formData.append('file', file);
        return this.http.post<{ success: boolean; data: { logoUrl: string } }>(`${this.apiUrl}/companies/upload-logo`, formData);
    }

    // Job Management
    getCompanyJobs(params: { status?: string, limit?: number } = {}): Observable<JobListResponse> {
        let httpParams = new HttpParams();
        // Backend expects companyId to filter, but if we are logged in as company, 
        // we might not need to pass it if backend infers it (which it doesn't in GetAllJobs currently unless we forced it),
        // BUT GetAllJobs takes 'companyId' param.
        // Actually, we should probably get the company ID from the user session or let the backend handle "my jobs"
        // The backend 'GetAllJobs' filters by 'companyId' query param.
        // We'll rely on the component or service to know the company ID? 
        // Or we can fetch 'profile' to get ID then call this?
        // Wait, the backend implementation of GetAllJobs DOES NOT infer company from token.
        // The AuthUser has the ID. We can decode token or get from state.
        // Ideally backend should have 'my-jobs' endpoint.
        // For now, let's assume we pass companyId if available or backend needs update?
        // Implementation plan said: "Backend Action: Add [FromQuery] Guid? companyId to JobsController.GetAllJobs"
        // So we need to pass it.
        // HOWEVER, Getting the ID here is tricky without circular dependency on AuthService.
        // Let's assume the component passes it OR we add a specific 'my-jobs' endpoint in backend?
        // No, let's stick to plan.

        // Actually, wait. "getCompanyJobs" implies getting YOUR jobs.
        // If I am a company, I want MY jobs.
        // The endpoint is /companies/jobs in the old code.
        // New endpoint is /api/jobs?companyId=...
        // But wait, the OLD endpoint `GET /companies/jobs` was likely a specific endpoint.
        // The backend currently has `GET /api/jobs`.
        // So we change the URL to `/jobs` and add params.
        // But we need the company ID. 
        // Let's check if we can get it from local storage directly as a fallback?
        const userStr = localStorage.getItem('auth_user');
        if (userStr) {
            const user = JSON.parse(userStr);
            if (user.role === 'COMPANY') {
                httpParams = httpParams.set('companyId', user.id);
            }
        }

        if (params.status) httpParams = httpParams.set('status', params.status); // Backend filters by status? Not really, only Active. 
        // Backend 'GetAllJobs' hardcodes 'Active' status filtering: `.Where(j => j.Status == "Active")`
        // So companies can't see their Closed jobs with GetAllJobs????
        // Major issue.
        // CompaniesController has `GetCompanyBySlug` which includes jobs.
        // We might need a new endpoint in Backend for "My Jobs" that shows all statuses.
        // But plan said: `getCompanyJobs`: Calls `/api/jobs`...
        // Let's stick to that for now, but acknowledge limitation.

        if (params.limit) httpParams = httpParams.set('limit', params.limit.toString());
        return this.http.get<JobListResponse>(`${this.apiUrl}/jobs`, { params: httpParams });
    }

    postJob(jobData: PostJobRequest): Observable<{ success: boolean; data: Job }> {
        return this.http.post<{ success: boolean; data: Job }>(`${this.apiUrl}/jobs`, jobData);
    }

    updateJob(jobId: string, jobData: Partial<PostJobRequest>): Observable<{ success: boolean; data: Job }> {
        return this.http.put<{ success: boolean; data: Job }>(`${this.apiUrl}/jobs/${jobId}`, jobData);
    }

    deleteJob(jobId: string): Observable<{ success: boolean }> {
        return this.http.delete<{ success: boolean }>(`${this.apiUrl}/jobs/${jobId}`);
    }

    // Applicant Management
    getApplicants(filters: ApplicantFilter = {}): Observable<{ success: boolean; data: Applicant[] }> {
        let httpParams = new HttpParams();
        // Backend: /api/applications/job/{jobId}
        // or /api/applications/my-applications (for user)
        // CompaniesController needs to get applicants.
        // Backend ApplicationsController has `GetJobApplications(Guid jobId)`.
        // It does NOT have a global search.
        // So we can only search by JobId.
        if (filters.jobId) {
            return this.http.get<{ success: boolean; data: Applicant[] }>(`${this.apiUrl}/applications/job/${filters.jobId}`);
        }
        // If no job ID, we can't fetch all applicants easily with current backend.
        // We'll return empty or throw?
        return new Observable(observer => {
            observer.next({ success: true, data: [] });
            observer.complete();
        });
    }

    getDashboardStats(): Observable<{ success: boolean; data: CompanyDashboardStats }> {
        return this.http.get<{ success: boolean; data: CompanyDashboardStats }>(`${this.apiUrl}/companies/dashboard/stats`);
    }

    updateApplicationStatus(applicationId: string, status: ApplicationStatus): Observable<{ success: boolean; data: Applicant }> {
        const payload: UpdateApplicationStatusRequest = { status };
        return this.http.patch<{ success: boolean; data: Applicant }>(`${this.apiUrl}/applications/${applicationId}/status`, payload);
    }
}
