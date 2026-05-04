import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { API_BASE_URL } from '../../core/config/api.config';
import { NpsResult } from '../../core/models/nps-result.model';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.scss'
})
export class AdminComponent implements OnInit {
  readonly auth = inject(AuthService);
  private readonly http = inject(HttpClient);

  data: NpsResult | null = null;
  loading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.load();
  }

  logout(): void {
    this.auth.logout();
  }

  load(): void {
    this.loading = true;
    this.errorMessage = null;

    this.http.get<NpsResult>(`${API_BASE_URL}/api/nps`).subscribe({
      next: (res) => {
        this.data = res;
        this.loading = false;
      },
      error: (err: unknown) => {
        this.loading = false;
        this.errorMessage = extractDetail(err) ?? 'No se pudieron obtener los resultados.';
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
