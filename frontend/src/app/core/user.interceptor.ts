import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CurrentUserService } from './current-user.service';

/** Identifica al usuario ante la API. No envía el header a otros destinos. */
export const userInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/api/')) return next(request);
  return next(request.clone({ setHeaders: { 'X-User': inject(CurrentUserService).email() } }));
};
