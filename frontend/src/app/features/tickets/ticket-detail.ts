import { DatePipe } from '@angular/common';
import { Component, ElementRef, computed, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { EMPTY, Subject, catchError, combineLatest, map, of, startWith, switchMap, tap, throwError } from 'rxjs';
import { ApiError } from '../../core/api-error';
import { NEXT_STATUSES, STATUS_LABELS, Ticket, TicketStatus } from '../../core/models';
import { TicketsService } from '../../core/tickets.service';
import { ToastService } from '../../core/toast.service';
import { PriorityBadge, StatusBadge } from '../../shared/badges';
import { ErrorState } from '../../shared/error-state';
import { Skeleton } from '../../shared/skeleton';
import { TicketComments } from './ticket-comments';

const ACTION_LABELS: Record<TicketStatus, string> = {
  Open: 'Volver a abierto',
  InProgress: 'Pasar a en progreso',
  Resolved: 'Marcar como resuelto',
  Closed: 'Cerrar ticket',
};

@Component({
  selector: 'app-ticket-detail',
  imports: [DatePipe, ErrorState, PriorityBadge, RouterLink, Skeleton, StatusBadge, TicketComments],
  templateUrl: './ticket-detail.html',
})
export class TicketDetail {
  private readonly tickets = inject(TicketsService);
  private readonly toasts = inject(ToastService);
  private readonly reload$ = new Subject<void>();
  private readonly change$ = new Subject<TicketStatus>();
  private readonly confirmButton = viewChild<ElementRef<HTMLButtonElement>>('confirmButton');

  protected readonly actionLabels = ACTION_LABELS;
  protected readonly ticket = signal<Ticket | null>(null);
  protected readonly error = signal<ApiError | null>(null);
  protected readonly changing = signal(false);
  protected readonly changeError = signal<ApiError | null>(null);
  protected readonly confirmingClose = signal(false);
  protected readonly nextStatuses = computed(() => {
    const ticket = this.ticket();
    return ticket ? NEXT_STATUSES[ticket.status] : [];
  });

  constructor() {
    const id$ = inject(ActivatedRoute).paramMap.pipe(
      map((params) => params.get('id') ?? ''),
      tap(() => {
        this.ticket.set(null);
        this.changeError.set(null);
        this.confirmingClose.set(false);
      }),
    );

    combineLatest([id$, this.reload$.pipe(startWith(undefined))])
      .pipe(
        tap(() => this.error.set(null)),
        switchMap(([id]) =>
          (/^\d+$/.test(id)
            ? this.tickets.get(Number(id))
            : throwError(() => new ApiError(404, 'El número de ticket no es válido.'))
          ).pipe(
            catchError((error: unknown) => {
              this.ticket.set(null);
              this.error.set(ApiError.from(error));
              return EMPTY;
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((ticket) => this.ticket.set(ticket));

    this.change$
      .pipe(
        switchMap((status) => {
          const ticket = this.ticket();
          if (!ticket) return EMPTY;
          this.changing.set(true);
          this.changeError.set(null);
          return this.tickets.changeStatus(ticket.id, status).pipe(
            catchError((error: unknown) => {
              this.showChangeError(ApiError.from(error));
              return of(null);
            }),
          );
        }),
        takeUntilDestroyed(),
      )
      .subscribe((updated) => {
        this.changing.set(false);
        this.confirmingClose.set(false);
        if (!updated) return;
        this.ticket.set(updated);
        this.toasts.show(`Estado cambiado a ${STATUS_LABELS[updated.status].toLowerCase()}.`);
      });
  }

  protected requestChange(status: TicketStatus): void {
    if (status !== 'Closed') {
      this.change$.next(status);
      return;
    }
    // Cerrar es definitivo: se confirma antes, con el foco en la confirmación.
    this.confirmingClose.set(true);
    setTimeout(() => this.confirmButton()?.nativeElement.focus());
  }

  protected confirmClose(): void {
    this.change$.next('Closed');
  }

  protected cancelClose(): void {
    this.confirmingClose.set(false);
  }

  protected reload(): void {
    this.reload$.next();
  }

  private showChangeError(error: ApiError): void {
    this.changeError.set(error);
    // Otro usuario lo modificó: se muestra su estado actual.
    if (error.status === 409 || error.status === 404) this.reload();
  }
}
