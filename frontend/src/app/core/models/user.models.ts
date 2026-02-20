export interface UserProfile {
    id: string;
    name: string;
    email: string; // Read-only usually
    phoneNumber?: string;
    address?: string;
    bio?: string;
    skills?: string[];
    experience?: Experience[];
    education?: Education[];
    resumeUrl?: string; // URL to the uploaded resume
    profilePictureUrl?: string; // URL to the profile picture
    socialLinks?: {
        linkedin?: string;
        github?: string;
        portfolio?: string;
    };
}

export interface Experience {
    title: string;
    company: string;
    startDate: string;
    endDate?: string; // Null/undefined for 'Present'
    description?: string;
}

export interface Education {
    degree: string;
    institution: string;
    graduationYear: number;
}
