import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'tickets' },
  {
    path: 'tickets',
    title: 'Tickets · HelpDesk',
    loadComponent: () => import('./features/tickets/ticket-list').then((m) => m.TicketList),
  },
  {
    path: 'tickets/nuevo',
    title: 'Nuevo ticket · HelpDesk',
    loadComponent: () => import('./features/tickets/ticket-create').then((m) => m.TicketCreate),
  },
  {
    path: 'tickets/:id',
    title: 'Detalle del ticket · HelpDesk',
    loadComponent: () => import('./features/tickets/ticket-detail').then((m) => m.TicketDetail),
  },
  {
    path: '**',
    title: 'Página no encontrada · HelpDesk',
    loadComponent: () => import('./shared/not-found').then((m) => m.NotFound),
  },
];
