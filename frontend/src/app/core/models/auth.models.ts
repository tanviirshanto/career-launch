export enum UserRole {
    USER = 'USER',
    COMPANY = 'COMPANY'
}

export interface User {
    id: string;
    name: string;
    email: string;
    role: UserRole;
    // Add other fields as they are discovered from API responses
}

export interface LoginRequest {
    email: string;
    password: string;
    role: UserRole;
}

export interface RegisterUserRequest {
    role: UserRole.USER;
    name: string;
    email: string;
    password: string;
    // Add other user registration fields if any
}

export interface RegisterCompanyRequest {
    role: UserRole.COMPANY;
    name: string;
    email: string;
    password: string;
    // Add other company registration fields if any
}

export interface AuthResponse {
    success: boolean;
    data: User;
    token: string;
}
