import { Injectable, signal } from '@angular/core';

const DURATION_MS = 4000;

/**
 * Aviso breve de una operación exitosa. Se muestra uno a la vez para no tapar la pantalla.
 * Los errores no van aquí: se muestran junto a lo que falló.
 */
@Injectable({ providedIn: 'root' })
export class ToastService {
  private readonly current = signal<string | null>(null);
  private timer?: ReturnType<typeof setTimeout>;
  readonly message = this.current.asReadonly();

  show(message: string): void {
    clearTimeout(this.timer);
    this.current.set(message);
    this.timer = setTimeout(() => this.dismiss(), DURATION_MS);
  }

  dismiss(): void {
    this.current.set(null);
  }
}
