import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { IdleTimeoutService } from '../../core/services/idle-timeout.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly idle = inject(IdleTimeoutService);

  readonly form = this.fb.nonNullable.group({
    username: ['', [Validators.required]],
    password: ['', [Validators.required]]
  });

  errorMessage: string | null = null;
  loading = false;

  submit(): void {
    if (this.form.invalid || this.loading) return;

    this.loading = true;
    this.errorMessage = null;

    const { username, password } = this.form.getRawValue();

    this.auth.login(username, password).subscribe({
      next: () => {
        this.loading = false;
        this.idle.start();
        const role = this.auth.role();
        void this.router.navigateByUrl(role === 'Administrador' ? '/resultados' : '/votar');
      },
      error: (err: unknown) => {
        this.loading = false;
        const msg = extractDetail(err);
        this.errorMessage = msg ?? 'No se pudo iniciar sesión.';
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
