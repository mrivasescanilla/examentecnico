import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { NewTicket, Page, Ticket, TicketComment, TicketQuery, TicketStatus } from './models';

@Injectable({ providedIn: 'root' })
export class TicketsService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/tickets';

  list(query: TicketQuery): Observable<Page<Ticket>> {
    let params = new HttpParams().set('page', query.page).set('pageSize', query.pageSize);
    if (query.status) params = params.set('status', query.status);
    if (query.priority) params = params.set('priority', query.priority);
    if (query.q) params = params.set('q', query.q);
    return this.http.get<Page<Ticket>>(this.url, { params });
  }

  get(id: number): Observable<Ticket> {
    return this.http.get<Ticket>(`${this.url}/${id}`);
  }

  create(ticket: NewTicket): Observable<Ticket> {
    return this.http.post<Ticket>(this.url, ticket);
  }

  changeStatus(id: number, status: TicketStatus): Observable<Ticket> {
    return this.http.patch<Ticket>(`${this.url}/${id}/status`, { status });
  }

  comments(id: number): Observable<TicketComment[]> {
    return this.http.get<TicketComment[]>(`${this.url}/${id}/comments`);
  }

  addComment(id: number, text: string): Observable<TicketComment> {
    return this.http.post<TicketComment>(`${this.url}/${id}/comments`, { text });
  }
}
