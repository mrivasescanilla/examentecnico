import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Params, Router, RouterLink } from '@angular/router';
import { EMPTY, Subject, catchError, combineLatest, debounceTime, map, startWith, switchMap, tap } from 'rxjs';
import { ApiError } from '../../core/api-error';
import { LIMITS, PRIORITIES, PRIORITY_LABELS, Page, STATUSES, STATUS_LABELS, Ticket } from '../../core/models';
import { TicketsService } from '../../core/tickets.service';
import { PriorityBadge, StatusBadge } from '../../shared/badges';
import { ErrorState } from '../../shared/error-state';
import { Pagination } from '../../shared/pagination';
import { Skeleton } from '../../shared/skeleton';
import { queryFromUrl } from './ticket-query';

const SEARCH_DEBOUNCE_MS = 350;

/** La URL es la fuente de verdad de los filtros: cambiarlos navega, y navegar carga los datos. */
@Component({
  selector: 'app-ticket-list',
  imports: [DatePipe, ErrorState, Pagination, PriorityBadge, ReactiveFormsModule, RouterLink, Skeleton, StatusBadge],
  templateUrl: './ticket-list.html',
})
export class TicketList {
  private readonly tickets = inject(TicketsService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly statuses = STATUSES;
  protected readonly priorities = PRIORITIES;
  protected readonly statusLabels = STATUS_LABELS;
  protected readonly priorityLabels = PRIORITY_LABELS;
  protected readonly maxQueryLength = LIMITS.query;

  private readonly query$ = this.route.queryParamMap.pipe(map(queryFromUrl));
  private readonly reload$ = new Subject<void>();

  protected readonly query = toSignal(this.query$, { requireSync: true });
  protected readonly hasFilters = computed(() => {
    const { status, priority, q } = this.query();
    return !!(status || priority || q);
  });

  protected readonly page = signal<Page<Ticket> | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<ApiError | null>(null);

  protected readonly search = new FormControl('', { nonNullable: true });
  /** Último texto buscado. Evita que la URL pise lo que el usuario sigue escribiendo. */
  private searched = '';

  constructor() {
    this.query$.pipe(takeUntilDestroyed()).subscribe(({ q = '' }) => {
      if (q === this.searched) return;
      this.searched = q;
      this.search.setValue(q, { emitEvent: false });
    });

    this.search.valueChanges
      .pipe(debounceTime(SEARCH_DEBOUNCE_MS), takeUntilDestroyed())
      .subscribe(() => this.applySearch());

    combineLatest([this.query$, this.reload$.pipe(startWith(undefined))])
      .pipe(
        tap(() => {
          this.loading.set(true);
          this.error.set(null);
        }),
        // switchMap cancela la petición anterior: nunca gana una respuesta atrasada.
        switchMap(([query]) =>
          this.tickets.list(query).pipe(
            catchError((error: unknown) => {
              this.error.set(ApiError.from(error));
              this.loading.set(false);
              return EMPTY;
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((page) => {
        // Página fuera de rango, por ejemplo desde un enlace antiguo.
        if (page.items.length === 0 && page.totalItems > 0) {
          this.navigate({ page: page.totalPages }, true);
          return;
        }
        this.page.set(page);
        this.loading.set(false);
      });
  }

  protected applySearch(): void {
    const q = this.search.value.trim();
    if (q === this.searched) return;
    this.searched = q;
    this.filter({ q });
  }

  protected filterBy(name: 'status' | 'priority', event: Event): void {
    this.filter({ [name]: (event.target as HTMLSelectElement).value });
  }

  protected clearFilters(): void {
    this.searched = '';
    this.search.setValue('', { emitEvent: false });
    this.filter({ status: null, priority: null, q: null });
  }

  protected goToPage(page: number): void {
    this.navigate({ page });
  }

  protected reload(): void {
    this.reload$.next();
  }

  private filter(params: Params): void {
    this.navigate({ ...params, page: null });
  }

  private navigate(params: Params, replaceUrl = false): void {
    // Los valores vacíos se quitan de la URL.
    const queryParams = Object.fromEntries(Object.entries(params).map(([key, value]) => [key, value || null]));
    void this.router.navigate([], { relativeTo: this.route, queryParams, queryParamsHandling: 'merge', replaceUrl });
  }
}
