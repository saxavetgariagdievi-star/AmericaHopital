import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

export const verifyGuard: CanActivateFn = () =>
{
    const router = inject(Router);

    const verified = localStorage.getItem('verified');
    const codeVerified = localStorage.getItem('code_verified');

    if (verified !== 'true' || codeVerified !== 'true')
    {
        router.navigate(['/verify']);
        return false;
    }

    return true;
};