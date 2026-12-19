import { Injectable, signal } from '@angular/core';

export interface AppUser {
  email: string;
  name: string;
}

/**
 * Usuarios de ejemplo de la API, que no expone un listado ni login.
 * Es una simulación: con autenticación real, este servicio leería la sesión.
 */
export const USERS: readonly AppUser[] = [
  { email: 'ana.perez@example.com', name: 'Ana Pérez' },
  { email: 'luis.soto@example.com', name: 'Luis Soto' },
  { email: 'carla.munoz@example.com', name: 'Carla Muñoz' },
];

const STORAGE_KEY = 'helpdesk.user';

@Injectable({ providedIn: 'root' })
export class CurrentUserService {
  private readonly current = signal(this.restore());
  readonly email = this.current.asReadonly();

  select(email: string): void {
    this.current.set(email);
    try {
      localStorage.setItem(STORAGE_KEY, email);
    } catch {
      // Sin almacenamiento (modo privado), la elección dura hasta recargar.
    }
  }

  private restore(): string {
    let saved: string | null = null;
    try {
      saved = localStorage.getItem(STORAGE_KEY);
    } catch {
      // Se usa el primer usuario.
    }
    return USERS.find((user) => user.email === saved)?.email ?? USERS[0].email;
  }
}
