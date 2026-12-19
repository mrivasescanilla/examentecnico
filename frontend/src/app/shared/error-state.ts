import { Component, input, output } from '@angular/core';
import { ApiError } from '../core/api-error';

/** Falla al cargar una sección: explica qué pasó y, si sirve de algo, permite reintentar. */
@Component({
  selector: 'app-error-state',
  template: `
    <div class="text-center p-4 p-md-5" role="alert">
      <h2 class="h5">{{ heading() }}</h2>
      <p class="mb-3">{{ error().message }}</p>
      @if (error().retryable) {
        <button type="button" class="btn btn-primary" (click)="retry.emit()">Reintentar</button>
      }
      <ng-content />
      @if (error().retryable && error().traceId; as traceId) {
        <p class="small text-secondary mt-3 mb-0 user-text">Código para soporte: {{ traceId }}</p>
      }
    </div>
  `,
})
export class ErrorState {
  readonly heading = input.required<string>();
  readonly error = input.required<ApiError>();
  readonly retry = output<void>();
}
