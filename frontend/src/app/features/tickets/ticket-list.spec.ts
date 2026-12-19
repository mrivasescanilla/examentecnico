import { TestBed } from '@angular/core/testing';
import { Router, convertToParamMap } from '@angular/router';
import { TICKET, open, pageOf } from './testing';
import { queryFromUrl } from './ticket-query';

const isList = (request: { url: string }) => request.url === '/api/tickets';

describe('Listado de tickets', () => {
  it('ignora los parámetros inválidos de la URL', () => {
    const query = queryFromUrl(convertToParamMap({ status: 'Nope', priority: 'Low', q: '  ', page: '-3' }));
    expect(query).toEqual({ status: undefined, priority: 'Low', q: undefined, page: 1, pageSize: 10 });
  });

  it('muestra el skeleton y luego los tickets', async () => {
    const view = await open('/tickets');
    expect(view.text()).toContain('Cargando tickets…');

    await view.reply(view.http.expectOne(isList), pageOf([TICKET]));
    expect(view.text()).not.toContain('Cargando');
    expect(view.find('tbody').textContent).toContain('Falla de VPN');
    expect(view.find('tbody').textContent).toContain('Abierto');
    expect(view.find('tbody').textContent).toContain('Alta');
  });

  it('filtrar vuelve a la página 1 y conserva los otros filtros', async () => {
    const view = await open('/tickets?priority=High&page=2');
    await view.reply(view.http.expectOne(isList), pageOf([TICKET], { page: 2, totalPages: 2, totalItems: 11 }));

    const status = view.find<HTMLSelectElement>('#status');
    status.value = 'Closed';
    status.dispatchEvent(new Event('change'));
    await view.stable();

    expect(TestBed.inject(Router).url).toBe('/tickets?priority=High&status=Closed');
    const { request } = view.http.expectOne(isList);
    expect(request.params.get('status')).toBe('Closed');
    expect(request.params.get('page')).toBe('1');
  });

  it('una búsqueda nueva cancela la anterior', async () => {
    const view = await open('/tickets');
    const first = view.http.expectOne(isList);

    view.type('#search', 'vpn');
    view.find('form').dispatchEvent(new Event('submit'));
    await view.stable();

    expect(first.cancelled).toBe(true);
    expect(view.http.expectOne(isList).request.params.get('q')).toBe('vpn');
  });

  it('una página fuera de rango lleva a la última', async () => {
    const view = await open('/tickets?page=99');
    await view.reply(view.http.expectOne(isList), pageOf([], { page: 99, totalItems: 12, totalPages: 2 }));
    expect(TestBed.inject(Router).url).toBe('/tickets?page=2');
    expect(view.http.expectOne(isList).request.params.get('page')).toBe('2');
  });

  it('sin resultados con filtros ofrece limpiarlos', async () => {
    const view = await open('/tickets?q=nada');
    await view.reply(view.http.expectOne(isList), pageOf([]));
    expect(view.text()).toContain('Ningún ticket coincide');

    view.button('Limpiar filtros').click();
    await view.stable();
    expect(TestBed.inject(Router).url).toBe('/tickets');
    expect(view.find<HTMLInputElement>('#search').value).toBe('');
  });

  it('si falla, permite reintentar', async () => {
    const view = await open('/tickets');
    await view.reply(view.http.expectOne(isList), { status: 500, traceId: 'abc' }, 500);
    expect(view.text()).toContain('No pudimos cargar los tickets');
    expect(view.text()).toContain('abc');

    view.button('Reintentar').click();
    await view.reply(view.http.expectOne(isList), pageOf([TICKET]));
    expect(view.text()).toContain('Falla de VPN');
  });
});
