import { NEXT_STATUSES, Ticket } from '../../core/models';
import { TICKET, open } from './testing';

const COMMENTS = '/api/tickets/1/comments';

async function openTicket(ticket: Ticket = TICKET) {
  const view = await open('/tickets/1');
  await view.reply(view.http.expectOne('/api/tickets/1'), ticket);
  await view.reply(view.http.expectOne(COMMENTS), []);
  return view;
}

describe('Detalle de ticket', () => {
  it('ofrece solo las transiciones que acepta la API', async () => {
    const view = await openTicket({ ...TICKET, status: 'InProgress' });
    expect(view.button('Marcar como resuelto')).toBeTruthy();
    expect(view.button('Volver a abierto')).toBeTruthy();
    expect(view.button('Cerrar ticket')).toBeUndefined();
    expect(NEXT_STATUSES.Closed).toEqual([]);
  });

  it('cambia el estado', async () => {
    const view = await openTicket();
    view.button('Pasar a en progreso').click();
    const request = view.http.expectOne('/api/tickets/1/status');
    expect(request.request.body).toEqual({ status: 'InProgress' });
    await view.reply(request, { ...TICKET, status: 'InProgress' });
    expect(view.find('app-status-badge').textContent).toContain('En progreso');
  });

  it('pide confirmación antes de cerrar', async () => {
    const view = await openTicket();
    view.button('Cerrar ticket').click();
    await view.stable();
    view.http.expectNone('/api/tickets/1/status');

    view.button('Sí, cerrar').click();
    await view.reply(view.http.expectOne('/api/tickets/1/status'), { ...TICKET, status: 'Closed' });
    expect(view.text()).toContain('El ticket está cerrado');
  });

  it('ante un conflicto explica el motivo y recarga el ticket', async () => {
    const view = await openTicket();
    view.button('Pasar a en progreso').click();
    await view.reply(view.http.expectOne('/api/tickets/1/status'),
      { status: 409, detail: 'No se puede cambiar.' }, 409);
    await view.reply(view.http.expectOne('/api/tickets/1'), { ...TICKET, status: 'Closed' });
    expect(view.text()).toContain('El ticket cambió mientras lo veías');
    expect(view.find('app-status-badge').textContent).toContain('Cerrado');
  });

  it('un ticket inexistente muestra cómo volver, sin reintentar', async () => {
    const view = await open('/tickets/99');
    await view.reply(view.http.expectOne('/api/tickets/99'), { status: 404 }, 404);
    expect(view.text()).toContain('No existe el ticket');
    expect(view.text()).toContain('Ir al listado');
    expect(view.button('Reintentar')).toBeUndefined();
  });

  it('un id que no es número no llega a la API', async () => {
    const view = await open('/tickets/abc');
    await view.stable();
    view.http.expectNone(() => true);
    expect(view.text()).toContain('No existe el ticket');
  });

  it('agrega un comentario y limpia el campo', async () => {
    const view = await openTicket();
    expect(view.text()).toContain('Aún no hay comentarios');
    view.type('#comment', ' Revisando ');
    view.find('form').dispatchEvent(new Event('submit'));
    const request = view.http.expectOne(COMMENTS);
    expect(request.request.body).toEqual({ text: 'Revisando' });
    await view.reply(request,
      { id: 5, ticketId: 1, text: 'Revisando', createdAt: TICKET.createdAt, createdBy: TICKET.createdBy }, 201);
    expect(view.find('app-ticket-comments li').textContent).toContain('Revisando');
    expect(view.find<HTMLTextAreaElement>('#comment').value).toBe('');
    expect(view.find('#comment-error').textContent).toBe('');
  });

  it('si fallan los comentarios, el ticket se sigue viendo', async () => {
    const view = await open('/tickets/1');
    await view.reply(view.http.expectOne('/api/tickets/1'), TICKET);
    await view.reply(view.http.expectOne(COMMENTS), { status: 500 }, 500);
    expect(view.text()).toContain('Falla de VPN');
    expect(view.text()).toContain('No pudimos cargar los comentarios');
  });
});
