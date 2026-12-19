import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from '../../app.routes';
import { errorInterceptor } from '../../core/error.interceptor';
import { Page, Ticket } from '../../core/models';

export const TICKET: Ticket = {
  id: 1,
  title: 'Falla de VPN',
  description: 'La VPN se corta',
  priority: 'High',
  status: 'Open',
  createdAt: '2026-12-01T09:00:00Z',
  updatedAt: '2026-12-01T09:00:00Z',
  createdBy: 'ana.perez@example.com',
};

export const pageOf = (items: Ticket[], overrides: Partial<Page<Ticket>> = {}): Page<Ticket> => ({
  items,
  page: 1,
  pageSize: 10,
  totalItems: items.length,
  totalPages: items.length ? 1 : 0,
  ...overrides,
});

/** Abre una ruta real de la aplicación, con la API simulada. */
export async function open(url: string) {
  TestBed.configureTestingModule({
    providers: [
      provideRouter(routes),
      provideHttpClient(withInterceptors([errorInterceptor])),
      provideHttpClientTesting(),
    ],
  });
  const harness = await RouterTestingHarness.create(url);
  const http = TestBed.inject(HttpTestingController);
  const root = () => harness.routeNativeElement!;

  return {
    http,
    text: () => root().textContent ?? '',
    find: <T extends HTMLElement>(selector: string) => root().querySelector<T>(selector)!,
    button: (label: string) =>
      [...root().querySelectorAll('button')].find((button) => button.textContent?.trim() === label)!,
    type(selector: string, value: string) {
      const field = root().querySelector<HTMLInputElement>(selector)!;
      field.value = value;
      field.dispatchEvent(new Event('input'));
    },
    async reply(request: TestRequest, body: object, status = 200) {
      request.flush(body, { status, statusText: 'x' });
      await harness.fixture.whenStable();
    },
    stable: () => harness.fixture.whenStable(),
  };
}
