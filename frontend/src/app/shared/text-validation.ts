import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/** Largo como lo mide la API: sin espacios en los extremos y con cada emoji como un carácter. */
export function textLength(value: string): number {
  return [...value.trim()].length;
}

export function requiredText({ min, max }: { min: number; max: number }): ValidatorFn {
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const length = textLength(control.value);
    if (length === 0) return { message: 'Este campo es obligatorio.' };
    if (length < min) return { message: `Escribe al menos ${min} caracteres (llevas ${length}).` };
    if (length > max) return { message: `Usa como máximo ${max} caracteres (llevas ${length}).` };
    return null;
  };
}

/** Mensaje a mostrar, o null si el campo es válido o el usuario aún no pasó por él. */
export function visibleError(control: AbstractControl): string | null {
  return control.touched && control.invalid ? (control.getError('message') as string) : null;
}

/** Muestra en el campo un error devuelto por la API. Desaparece al editar el valor. */
export function setServerError(control: AbstractControl, message: string): void {
  control.setErrors({ message });
  control.markAsTouched();
}
