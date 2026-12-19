import { Component, DestroyRef, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../core/api-error';
import { LIMITS, PRIORITIES, PRIORITY_LABELS, TicketPriority } from '../../core/models';
import { TicketsService } from '../../core/tickets.service';
import { ToastService } from '../../core/toast.service';
import { TextField } from '../../shared/text-field';
import { requiredText, setServerError, textLength, visibleError } from '../../shared/text-validation';

@Component({
  selector: 'app-ticket-create',
  imports: [ReactiveFormsModule, RouterLink, TextField],
  templateUrl: './ticket-create.html',
})
export class TicketCreate {
  private readonly tickets = inject(TicketsService);
  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly titleField = viewChild.required<TextField>('titleField');
  private readonly descriptionField = viewChild.required<TextField>('descriptionField');

  protected readonly limits = LIMITS;
  protected readonly priorities = PRIORITIES;
  protected readonly priorityLabels = PRIORITY_LABELS;
  protected readonly textLength = textLength;
  protected readonly visibleError = visibleError;

  protected readonly form = new FormGroup({
    title: new FormControl('', { nonNullable: true, validators: requiredText(LIMITS.title) }),
    description: new FormControl('', { nonNullable: true, validators: requiredText(LIMITS.description) }),
    priority: new FormControl<TicketPriority>('Medium', { nonNullable: true }),
  });
  protected readonly submitting = signal(false);
  protected readonly error = signal<ApiError | null>(null);

  protected submit(): void {
    if (this.submitting()) return;

    this.error.set(null);
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      this.focusFirstInvalid();
      return;
    }

    this.submitting.set(true);
    const { title, description, priority } = this.form.getRawValue();
    this.tickets
      .create({ title: title.trim(), description: description.trim(), priority })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (ticket) => {
          this.toasts.show('Ticket creado.');
          void this.router.navigate(['/tickets', ticket.id], { replaceUrl: true });
        },
        error: (error: unknown) => this.showError(ApiError.from(error)),
      });
  }

  private showError(error: ApiError): void {
    for (const [field, message] of Object.entries(error.fieldErrors)) {
      const control = this.form.get(field);
      if (control) setServerError(control, message);
    }
    this.error.set(error);
    this.submitting.set(false);
    this.focusFirstInvalid();
  }

  private focusFirstInvalid(): void {
    if (this.form.controls.title.invalid) this.titleField().focus();
    else if (this.form.controls.description.invalid) this.descriptionField().focus();
  }
}
