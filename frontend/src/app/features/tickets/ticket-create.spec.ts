import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { TICKET, open } from './testing';

describe('Crear ticket', () => {
  const fill = async (title: string, description: string) => {
    const view = await open('/tickets/nuevo');
    view.type('#title', title);
    view.type('#description', description);
    view.find('form').dispatchEvent(new Event('submit'));
    await view.stable();
    return view;
  };

  it('no envía un formulario inválido y explica cada error', async () => {
    const view = await fill('abc', '');
    view.http.expectNone('/api/tickets');
    expect(view.find('#title-error').textContent).toContain('al menos 5 caracteres (llevas 3)');
    expect(view.find('#description-error').textContent).toContain('obligatorio');
    expect(view.find('#title').getAttribute('aria-invalid')).toBe('true');
  });

  it('envía los textos sin espacios sobrantes y abre el ticket creado', async () => {
    const view = await fill('  Falla de VPN ', ' La VPN se corta ');
    const request = view.http.expectOne('/api/tickets');
    expect(request.request.body).toEqual({
      title: 'Falla de VPN',
      description: 'La VPN se corta',
      priority: 'Medium',
    });
    expect(view.find<HTMLButtonElement>('button[type=submit]').disabled).toBe(true);

    await view.reply(request, { ...TICKET, id: 7 }, 201);
    expect(TestBed.inject(Router).url).toBe('/tickets/7');
  });

  it('muestra los errores de la API junto al campo', async () => {
    const view = await fill('Falla de VPN', 'La VPN se corta');
    await view.reply(view.http.expectOne('/api/tickets'),
      { status: 400, errors: { title: ['Contiene caracteres no permitidos.'] } }, 400);
    expect(view.find('#title-error').textContent).toContain('no permitidos');
    expect(view.find<HTMLButtonElement>('button[type=submit]').disabled).toBe(false);
  });

  it('si el servidor falla, conserva lo escrito', async () => {
    const view = await fill('Falla de VPN', 'La VPN se corta');
    await view.reply(view.http.expectOne('/api/tickets'), { status: 500 }, 500);
    expect(view.text()).toContain('Lo que escribiste sigue aquí');
    expect(view.find<HTMLInputElement>('#title').value).toBe('Falla de VPN');
  });
});
