import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const voterGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.role() === 'Votante') return true;

  if (auth.role() === 'Administrador') {
    void router.navigateByUrl('/resultados');
    return false;
  }

  void router.navigateByUrl('/login');
  return false;
};
