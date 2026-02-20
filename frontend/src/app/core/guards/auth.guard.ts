import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { AuthService } from '../auth/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
    const authService = inject(AuthService);
    const router = inject(Router);

    // Check if user is authenticated using the signal
    if (authService.isAuthenticated()) {
        return true;
    }

    // Redirect to login page if not authenticated
    return router.createUrlTree(['/auth/login']);
};
