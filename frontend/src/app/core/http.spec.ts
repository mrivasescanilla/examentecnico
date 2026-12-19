import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ApiError } from './api-error';
import { CurrentUserService } from './current-user.service';
import { errorInterceptor } from './error.interceptor';
import { TicketsService } from './tickets.service';
import { userInterceptor } from './user.interceptor';

describe('TicketsService con sus interceptores', () => {
  let service: TicketsService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([userInterceptor, errorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    service = TestBed.inject(TicketsService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  function failWith(status: number, body: unknown): ApiError {
    let received: unknown;
    service.get(1).subscribe({ error: (error: unknown) => (received = error) });
    http.expectOne('/api/tickets/1').flush(body as object, { status, statusText: 'x' });
    expect(received).toBeInstanceOf(ApiError);
    return received as ApiError;
  }

  it('envía solo los filtros con valor', () => {
    service.list({ status: 'Open', q: 'vpn & red', page: 2, pageSize: 10 }).subscribe();
    const { request } = http.expectOne((r) => r.url === '/api/tickets');
    expect(request.params.keys().sort()).toEqual(['page', 'pageSize', 'q', 'status']);
    expect(request.params.get('q')).toBe('vpn & red');
  });

  it('identifica al usuario elegido en X-User', () => {
    TestBed.inject(CurrentUserService).select('luis.soto@example.com');
    service.addComment(3, 'Hola').subscribe();
    const { request } = http.expectOne('/api/tickets/3/comments');
    expect(request.headers.get('X-User')).toBe('luis.soto@example.com');
    expect(request.body).toEqual({ text: 'Hola' });
  });

  it('400: entrega el primer mensaje de cada campo', () => {
    const error = failWith(400, { status: 400, errors: { title: ['Muy corto.', 'Otro.'] } });
    expect(error.fieldErrors).toEqual({ title: 'Muy corto.' });
    expect(error.retryable).toBe(false);
  });

  it('409: muestra el motivo que da la API', () => {
    expect(failWith(409, { status: 409, detail: 'No se puede.' }).message).toBe('No se puede.');
  });

  it('500: conserva el traceId y permite reintentar', () => {
    const error = failWith(500, { status: 500, traceId: 'abc' });
    expect(error.traceId).toBe('abc');
    expect(error.retryable).toBe(true);
  });

  it('API apagada: lo informa como problema de conexión', () => {
    const error = failWith(500, 'proxy error');
    expect(error.status).toBe(0);
    expect(error.message).toContain('conectar');
  });
});
