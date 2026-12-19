import { ParamMap } from '@angular/router';
import { LIMITS, PRIORITIES, STATUSES, TicketQuery } from '../../core/models';

export const PAGE_SIZE = 10;

/** Lee los filtros de la URL. Los valores inválidos se ignoran: cualquiera puede editarla a mano. */
export function queryFromUrl(params: ParamMap): TicketQuery {
  const page = Number(params.get('page') ?? 1);
  return {
    status: STATUSES.find((status) => status === params.get('status')),
    priority: PRIORITIES.find((priority) => priority === params.get('priority')),
    q: params.get('q')?.trim().slice(0, LIMITS.query) || undefined,
    page: Number.isInteger(page) && page >= 1 && page <= LIMITS.page ? page : 1,
    pageSize: PAGE_SIZE,
  };
}
