import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { API_BASE_URL } from '../../core/config/api.config';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-voter',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './voter.component.html',
  styleUrl: './voter.component.scss'
})
export class VoterComponent {
  private readonly http = inject(HttpClient);
  readonly auth = inject(AuthService);

  readonly scores = Array.from({ length: 11 }, (_, i) => i as 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10);

  loading = false;
  completed = false;
  errorMessage: string | null = null;

  logout(): void {
    this.auth.logout();
  }

  select(score: number): void {
    if (this.loading || this.completed) return;

    this.loading = true;
    this.errorMessage = null;

    this.http.post(`${API_BASE_URL}/api/votes`, { score }).subscribe({
      next: () => {
        this.loading = false;
        this.completed = true;
      },
      error: (err: unknown) => {
        this.loading = false;
        this.errorMessage = extractDetail(err) ?? 'No se pudo guardar la calificación.';
      }
    });
  }

}

function extractDetail(err: unknown): string | null {
  if (typeof err === 'object' && err !== null && 'error' in err) {
    const body = (err as { error?: unknown }).error;
    if (typeof body === 'object' && body !== null && 'detail' in body) {
      const detail = (body as { detail?: unknown }).detail;
      return typeof detail === 'string' ? detail : null;
    }
  }

  return null;
}
