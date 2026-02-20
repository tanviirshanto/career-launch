import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserProfile } from '../models/user.models';

@Injectable({
    providedIn: 'root'
})
export class UserService {
    private apiUrl = environment.apiBaseUrl;

    constructor(private http: HttpClient) { }

    getProfile(): Observable<{ success: boolean; data: UserProfile }> {
        return this.http.get<{ success: boolean; data: UserProfile }>(`${this.apiUrl}/users/profile`);
    }

    updateProfile(data: Partial<UserProfile>): Observable<{ success: boolean; data: UserProfile }> {
        return this.http.put<{ success: boolean; data: UserProfile }>(`${this.apiUrl}/users/profile`, data);
    }

    uploadResume(file: File): Observable<{ success: boolean; data: { resumeUrl: string } }> {
        const formData = new FormData();
        formData.append('file', file);
        return this.http.post<{ success: boolean; data: { resumeUrl: string } }>(`${this.apiUrl}/users/upload-resume`, formData);
    }

    uploadProfilePicture(file: File): Observable<{ success: boolean; data: { profilePictureUrl: string } }> {
        const formData = new FormData();
        formData.append('file', file);
        return this.http.post<{ success: boolean; data: { profilePictureUrl: string } }>(`${this.apiUrl}/users/upload-profile-picture`, formData);
    }
}
