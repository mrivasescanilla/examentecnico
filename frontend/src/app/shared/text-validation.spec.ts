import { FormControl } from '@angular/forms';
import { requiredText, setServerError, textLength, visibleError } from './text-validation';

describe('validación de texto', () => {
  const create = (value: string) =>
    new FormControl(value, { nonNullable: true, validators: requiredText({ min: 5, max: 10 }) });

  it.each([
    ['', false],
    ['     ', false],
    ['abcd', false],
    ['  abcd  ', false],
    ['abcde', true],
    ['abcdefghij', true],
    ['  abcdefghij  ', true],
    ['abcdefghijk', false],
  ])('"%s" válido: %s', (value, valid) => {
    expect(create(value).valid).toBe(valid);
  });

  it('cuenta un emoji como un carácter, igual que la API', () => {
    expect(textLength('😀😀😀')).toBe(3);
  });

  it('muestra el error solo después de pasar por el campo', () => {
    const control = create('');
    expect(visibleError(control)).toBeNull();
    control.markAsTouched();
    expect(visibleError(control)).toBe('Este campo es obligatorio.');
  });

  it('el error del servidor desaparece al editar', () => {
    const control = create('abcde');
    setServerError(control, 'No permitido.');
    expect(visibleError(control)).toBe('No permitido.');
    control.setValue('abcdef');
    expect(visibleError(control)).toBeNull();
  });
});
