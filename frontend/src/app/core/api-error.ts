import { HttpErrorResponse } from '@angular/common/http';

/** Único tipo de error que reciben las pantallas, con un mensaje listo para mostrar. */
export class ApiError extends Error {
  constructor(
    readonly status: number,
    message: string,
    readonly fieldErrors: Readonly<Record<string, string>> = {},
    readonly traceId?: string,
  ) {
    super(message);
    this.name = 'ApiError';
  }

  /** Reintentar lo mismo puede funcionar: fallas del servidor o de conexión. */
  get retryable(): boolean {
    return this.status === 0 || this.status >= 500;
  }

  static from(error: unknown): ApiError {
    if (error instanceof ApiError) return error;
    if (!(error instanceof HttpErrorResponse)) {
      return new ApiError(500, 'Ocurrió un error inesperado. Inténtalo de nuevo.');
    }

    const problem = asProblem(error.error);

    // Con la API apagada, el proxy responde 5xx sin el formato de error de la API.
    if (error.status === 0 || (error.status >= 500 && !problem)) {
      return new ApiError(0, 'No pudimos conectar con el servidor. Revisa tu conexión e inténtalo de nuevo.');
    }

    return new ApiError(
      error.status,
      messageFor(error.status, problem?.detail),
      firstMessages(problem?.errors),
      problem?.traceId,
    );
  }
}

interface Problem {
  detail?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

function asProblem(body: unknown): Problem | null {
  return typeof body === 'object' && body !== null && 'status' in body ? (body as Problem) : null;
}

function messageFor(status: number, detail?: string): string {
  switch (status) {
    case 400:
      return 'Hay datos que corregir. Revisa los campos e inténtalo de nuevo.';
    case 401:
      return 'El usuario seleccionado no es válido. Elige otro en la cabecera.';
    case 404:
      return 'No encontramos lo que buscas. Puede que el enlace esté mal escrito.';
    case 409:
      return detail ?? 'El ticket cambió mientras lo editabas.';
    default:
      return 'Ocurrió un error en el servidor. Inténtalo de nuevo en unos minutos.';
  }
}

function firstMessages(errors: Record<string, string[]> = {}): Record<string, string> {
  return Object.fromEntries(
    Object.entries(errors).map(([field, messages]) => [field, messages[0] ?? 'Valor inválido.']),
  );
}
