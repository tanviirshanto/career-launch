import { UserProfile } from './user.models';
import { Job } from './job.models';

export interface Company {
    id: string;
    name: string;
    email: string;
    logo?: string;
    website?: string;
    description?: string;
    location?: string;
    foundedDate?: string;
    size?: string;
    socialLinks?: {
        linkedin?: string;
        twitter?: string;
        facebook?: string;
    };
}

export interface Applicant {
    id: string;
    user: UserProfile; // The job seeker basic info
    job: Job;   // The job applied for
    coverLetter: string;
    resumeUrl?: string; // If resume is stored on application or derived from user profile
    status: ApplicationStatus;
    appliedAt: string;
}

export enum ApplicationStatus {
    NEW = 'New',
    SHORTLISTED = 'Shortlisted',
    INTERVIEWED = 'Interviewed',
    REJECTED = 'Rejected',
    HIRED = 'Hired'
}

export interface UpdateApplicationStatusRequest {
    status: ApplicationStatus;
}

export interface PostJobRequest {
    title: string;
    type: string;
    location: string;
    salaryMin?: number;
    salaryMax?: number;
    description: string;
    requirements?: string;
    skills?: string[];
    experienceLevel: string;
}

export interface ApplicantFilter {
    jobId?: string;
    status?: ApplicationStatus;
    search?: string;
    sort?: string;
    limit?: number;
}

export interface CompanyDashboardStats {
    totalJobs: number;
    activeJobs: number;
    totalApplicants: number;
    totalApplications: number;
    pendingReviews: number;
    shortLists: number;
}
