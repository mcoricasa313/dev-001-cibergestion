import { HttpBackend, HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, Subject, catchError, tap, throwError } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import { AuthTokens } from '../models/auth-tokens.model';

const STORAGE_KEY = 'nps_auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly httpPlain = new HttpClient(inject(HttpBackend));
  private readonly router = inject(Router);

  private readonly tokens = signal<AuthTokens | null>(this.readStored());

  readonly logout$ = new Subject<void>();

  readonly isAuthenticated = computed(() => !!this.tokens()?.accessToken);
  readonly role = computed(() => this.tokens()?.role ?? null);
  readonly username = computed(() => this.tokens()?.username ?? null);

  getAccessToken(): string | null {
    return this.tokens()?.accessToken ?? null;
  }

  login(username: string, password: string): Observable<AuthTokens> {
    return this.http
      .post<AuthTokens>(`${API_BASE_URL}/api/auth/login`, { username, password })
      .pipe(tap((t) => this.persist(t)));
  }

  logout(): void {
    sessionStorage.removeItem(STORAGE_KEY);
    this.tokens.set(null);
    this.logout$.next();
    void this.router.navigateByUrl('/login');
  }

  refreshTokens(): Observable<AuthTokens> {
    const refresh = this.tokens()?.refreshToken;
    if (!refresh) {
      return throwError(() => new Error('Sin refresh token'));
    }

    return this.httpPlain
      .post<AuthTokens>(`${API_BASE_URL}/api/auth/refresh`, { refreshToken: refresh })
      .pipe(
        tap((t) => this.persist(t)),
        catchError((err) => {
          this.logout();
          return throwError(() => err);
        })
      );
  }

  private persist(tokens: AuthTokens): void {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(tokens));
    this.tokens.set(tokens);
  }

  private readStored(): AuthTokens | null {
    const raw = sessionStorage.getItem(STORAGE_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as AuthTokens;
    } catch {
      return null;
    }
  }
}
