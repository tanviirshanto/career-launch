export enum JobType {
    FULL_TIME = 'Full-Time',
    PART_TIME = 'Part-Time',
    CONTRACT = 'Contract',
    FREELANCE = 'Freelance',
    INTERNSHIP = 'Internship'
}

export enum ExperienceLevel {
    ENTRY = 'Entry',
    MID = 'Mid',
    SENIOR = 'Senior',
    EXPERT = 'Expert',
    LEAD = 'Lead'
}

export interface Job {
    id: string;
    title: string;
    slug: string;
    type: JobType;
    location: string;
    salaryMin?: number;
    salaryMax?: number;
    description: string;
    requirements?: string;
    skills?: string[];
    experienceLevel: ExperienceLevel;
    category?: string;
    companyId: string;
    companyName?: string; // Often included in list view
    companyLogo?: string;
    company?: {
        id: string;
        name: string;
        logoUrl?: string;
        location?: string;
    };
    createdAt: string;
    status: 'Active' | 'Closed' | 'Draft';
    applicants?: number;
    applicantsCount?: number;
}

export interface JobSearchFilters {
    page?: number;
    limit?: number;
    search?: string;
    type?: JobType;
    experienceLevel?: ExperienceLevel;
    sort?: string;
}

export interface JobListResponse {
    success: boolean;
    count: number;
    pagination: {
        page: number;
        limit: number;
        totalPages: number;
    };
    data: Job[];
}

export interface JobDetailsResponse {
    success: boolean;
    data: Job;
}

export interface RelatedJobsResponse {
    success: boolean;
    data: Job[];
}

export interface ApplyJobRequest {
    coverLetter: string;
}

export interface ApplyJobResponse {
    success: boolean;
    message: string;
}

export interface Application {
    id: string;
    jobId: string;
    userId: string;
    coverLetter: string;
    resumeUrl: string;
    status: 'New' | 'Shortlisted' | 'Interviewed' | 'Rejected' | 'Hired';
    createdAt: string;
    updatedAt: string;
    job: Job;
}

export interface MyApplicationsResponse {
    success: boolean;
    count: number;
    data: Application[];
}
