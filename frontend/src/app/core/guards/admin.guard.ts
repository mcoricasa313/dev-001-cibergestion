import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.role() === 'Administrador') return true;

  if (auth.role() === 'Votante') {
    void router.navigateByUrl('/votar');
    return false;
  }

  void router.navigateByUrl('/login');
  return false;
};
