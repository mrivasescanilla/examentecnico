import { Component, ElementRef, computed, input, viewChild } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

/** Campo de texto con label, contador y error enlazados para lectores de pantalla. */
@Component({
  selector: 'app-text-field',
  imports: [ReactiveFormsModule],
  template: `
    <label class="form-label fw-semibold" [for]="fieldId()">{{ label() }}</label>
    @if (rows()) {
      <textarea #field class="form-control" [id]="fieldId()" [rows]="rows()" [formControl]="control()"
        [class.is-invalid]="error()" [attr.aria-invalid]="!!error()" [attr.aria-describedby]="describedBy()"
      ></textarea>
    } @else {
      <input #field class="form-control" type="text" autocomplete="off" [id]="fieldId()" [formControl]="control()"
        [class.is-invalid]="error()" [attr.aria-invalid]="!!error()" [attr.aria-describedby]="describedBy()" />
    }
    <div class="d-flex justify-content-between gap-3 small mt-1">
      <span class="text-danger" [id]="fieldId() + '-error'">{{ error() }}</span>
      <span class="text-nowrap" [class.text-danger]="length() > max()" [class.text-secondary]="length() <= max()"
        [id]="fieldId() + '-count'">{{ length() }} / {{ max() }}</span>
    </div>
  `,
})
export class TextField {
  readonly fieldId = input.required<string>();
  readonly label = input.required<string>();
  readonly control = input.required<FormControl<string>>();
  readonly length = input.required<number>();
  readonly max = input.required<number>();
  readonly error = input<string | null>(null);
  /** Con valor, se muestra como textarea de esa cantidad de líneas. */
  readonly rows = input<number>();

  private readonly field = viewChild.required<ElementRef<HTMLElement>>('field');
  protected readonly describedBy = computed(() => `${this.fieldId()}-error ${this.fieldId()}-count`);

  focus(): void {
    this.field().nativeElement.focus();
  }
}
