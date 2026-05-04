import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

function isAuthApiRequest(url: string): boolean {
  const rawPath = url.startsWith('http') ? new URL(url).pathname : (url.split('?')[0] ?? '');
  const path = rawPath.replace(/\/+$/, '') || '/';
  return path.endsWith('/api/auth/login') || path.endsWith('/api/auth/refresh');
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);

  const isAuthCall = isAuthApiRequest(req.url);

  let outbound = req;

  if (!isAuthCall) {
    const token = auth.getAccessToken();
    if (token) {
      outbound = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
    }
  }

  return next(outbound).pipe(
    catchError((err: unknown) => {
      if (!(err instanceof HttpErrorResponse) || err.status !== 401 || isAuthCall) {
        return throwError(() => err);
      }

      return auth.refreshTokens().pipe(
        switchMap(() => {
          const token = auth.getAccessToken();
          const retry = req.clone({
            setHeaders: token ? { Authorization: `Bearer ${token}` } : {}
          });
          return next(retry);
        }),
        catchError((e) => throwError(() => e))
      );
    })
  );
};
