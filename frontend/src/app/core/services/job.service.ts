import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Job, JobListResponse, JobDetailsResponse, RelatedJobsResponse, JobSearchFilters, ApplyJobRequest, ApplyJobResponse, Application, MyApplicationsResponse } from '../models/job.models';

@Injectable({
    providedIn: 'root'
})
export class JobService {
    private apiUrl = environment.apiBaseUrl;

    constructor(private http: HttpClient) { }

    getJobs(filters: JobSearchFilters = {}): Observable<JobListResponse> {
        let params = new HttpParams();

        if (filters.page) params = params.set('page', filters.page);
        if (filters.limit) params = params.set('limit', filters.limit);
        if (filters.search) params = params.set('search', filters.search);
        if (filters.type) params = params.set('type', filters.type);
        if (filters.experienceLevel) params = params.set('experienceLevel', filters.experienceLevel);
        if (filters.sort) params = params.set('sort', filters.sort);

        return this.http.get<JobListResponse>(`${this.apiUrl}/jobs`, { params });
    }

    getJobBySlug(slug: string): Observable<JobDetailsResponse> {
        return this.http.get<JobDetailsResponse>(`${this.apiUrl}/jobs/${slug}`);
    }

    getRelatedJobs(jobId: string): Observable<RelatedJobsResponse> {
        return this.http.get<RelatedJobsResponse>(`${this.apiUrl}/jobs/${jobId}/related`);
    }

    applyForJob(jobId: string, data: ApplyJobRequest): Observable<ApplyJobResponse> {
        // Backend expects { jobId, coverLetter } in body
        const payload = { ...data, jobId };
        return this.http.post<ApplyJobResponse>(`${this.apiUrl}/applications/apply`, payload);
    }

    getMyApplications(): Observable<MyApplicationsResponse> {
        return this.http.get<MyApplicationsResponse>(`${this.apiUrl}/applications/my-applications`);
    }

    getRecommendedJobs(): Observable<RelatedJobsResponse> {
        return this.http.get<RelatedJobsResponse>(`${this.apiUrl}/jobs/recommendations`);
    }
}
