import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

function decodePermissionsFromToken(token: string): string[] {
  try {
    const payload = JSON.parse(atob(token.split('.')[1]));
    const claims = payload['permission'];
    if (!claims) return [];
    return Array.isArray(claims) ? claims : [claims];
  } catch { return []; }
}

export function permissionGuard(required: string): CanActivateFn {
  return () => {
    const router = inject(Router);
    const token = localStorage.getItem('auth_token');
    if (!token) { router.navigateByUrl('/login'); return false; }
    const perms = decodePermissionsFromToken(token);
    if (perms.includes(required)) return true;
    router.navigateByUrl('/login');
    return false;
  };
}