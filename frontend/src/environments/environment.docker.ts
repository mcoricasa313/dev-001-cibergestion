import type { Environment } from './environment.model';

/** Producción detrás de nginx: las llamadas van al mismo origen vía proxy /api/. */
export const environment: Environment = {
  production: true,
  apiBaseUrl: ''
};
