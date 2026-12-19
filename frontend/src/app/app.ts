import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { CurrentUserService, USERS } from './core/current-user.service';
import { ToastService } from './core/toast.service';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly users = USERS;
  protected readonly currentUser = inject(CurrentUserService);
  protected readonly toasts = inject(ToastService);

  protected selectUser(event: Event): void {
    this.currentUser.select((event.target as HTMLSelectElement).value);
  }

  // Con <base href="/">, un enlace a "#contenido" navegaría a la portada.
  protected skipTo(event: Event, main: HTMLElement): void {
    event.preventDefault();
    main.focus();
  }
}
