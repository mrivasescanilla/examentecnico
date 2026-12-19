import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  template: `
    <div class="panel text-center p-5">
      <h1 class="h4">Esta página no existe</h1>
      <p>Puede que el enlace esté mal escrito.</p>
      <a class="btn btn-primary" routerLink="/tickets">Ir al listado de tickets</a>
    </div>
  `,
})
export class NotFound {}
