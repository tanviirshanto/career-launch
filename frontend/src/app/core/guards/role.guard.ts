import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { AuthService } from '../auth/auth.service';
import { UserRole } from '../models/auth.models';

export const roleGuard: CanActivateFn = (route, state) => {
    const authService = inject(AuthService);
    const router = inject(Router);
    const user = authService.currentUser();

    if (!user) {
        return router.createUrlTree(['/auth/login']);
    }

    const expectedRoles = route.data['roles'] as UserRole[];

    if (expectedRoles && expectedRoles.includes(user.role)) {
        return true;
    }

    // If user is authenticated but doesn't have the right role, redirect to their dashboard
    if (user.role === UserRole.COMPANY) {
        return router.createUrlTree(['/company/dashboard']);
    } else {
        return router.createUrlTree(['/job-seeker/dashboard']);
    }
};
