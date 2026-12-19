import { DatePipe } from '@angular/common';
import { Component, DestroyRef, inject, input, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { EMPTY, Subject, catchError, combineLatest, startWith, switchMap, tap } from 'rxjs';
import { ApiError } from '../../core/api-error';
import { LIMITS, TicketComment } from '../../core/models';
import { TicketsService } from '../../core/tickets.service';
import { ToastService } from '../../core/toast.service';
import { ErrorState } from '../../shared/error-state';
import { Skeleton } from '../../shared/skeleton';
import { TextField } from '../../shared/text-field';
import { requiredText, setServerError, textLength, visibleError } from '../../shared/text-validation';

/** Se carga aparte del ticket: si fallan los comentarios, el resto de la pantalla sigue sirviendo. */
@Component({
  selector: 'app-ticket-comments',
  imports: [DatePipe, ErrorState, Skeleton, TextField],
  templateUrl: './ticket-comments.html',
})
export class TicketComments {
  readonly ticketId = input.required<number>();

  private readonly tickets = inject(TicketsService);
  private readonly toasts = inject(ToastService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload$ = new Subject<void>();
  private readonly textField = viewChild.required<TextField>('textField');

  protected readonly limits = LIMITS.comment;
  protected readonly textLength = textLength;
  protected readonly visibleError = visibleError;

  protected readonly comments = signal<TicketComment[] | null>(null);
  protected readonly loadError = signal<ApiError | null>(null);
  protected readonly text = new FormControl('', { nonNullable: true, validators: requiredText(LIMITS.comment) });
  protected readonly submitting = signal(false);
  protected readonly submitError = signal<ApiError | null>(null);

  constructor() {
    combineLatest([toObservable(this.ticketId), this.reload$.pipe(startWith(undefined))])
      .pipe(
        tap(() => {
          this.comments.set(null);
          this.loadError.set(null);
        }),
        switchMap(([id]) =>
          this.tickets.comments(id).pipe(
            catchError((error: unknown) => {
              this.loadError.set(ApiError.from(error));
              return EMPTY;
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((comments) => this.comments.set(comments));
  }

  protected reload(): void {
    this.reload$.next();
  }

  protected submit(event: Event): void {
    event.preventDefault();
    if (this.submitting()) return;

    this.submitError.set(null);
    this.text.markAsTouched();
    if (this.text.invalid) {
      this.textField().focus();
      return;
    }

    this.submitting.set(true);
    this.tickets
      .addComment(this.ticketId(), this.text.value.trim())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (comment) => {
          this.text.reset();
          this.submitting.set(false);
          this.toasts.show('Comentario agregado.');
          const loaded = this.comments();
          if (loaded) this.comments.set([...loaded, comment]);
          else this.reload();
        },
        error: (error: unknown) => {
          const apiError = ApiError.from(error);
          const fieldError = apiError.fieldErrors['text'];
          if (fieldError) setServerError(this.text, fieldError);
          this.submitError.set(apiError);
          this.submitting.set(false);
        },
      });
  }
}
