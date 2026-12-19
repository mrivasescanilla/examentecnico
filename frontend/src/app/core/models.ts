export const PRIORITIES = ['Low', 'Medium', 'High', 'Critical'] as const;
export type TicketPriority = (typeof PRIORITIES)[number];

export const STATUSES = ['Open', 'InProgress', 'Resolved', 'Closed'] as const;
export type TicketStatus = (typeof STATUSES)[number];

export const PRIORITY_LABELS: Record<TicketPriority, string> = {
  Low: 'Baja',
  Medium: 'Media',
  High: 'Alta',
  Critical: 'Crítica',
};

export const STATUS_LABELS: Record<TicketStatus, string> = {
  Open: 'Abierto',
  InProgress: 'En progreso',
  Resolved: 'Resuelto',
  Closed: 'Cerrado',
};

/** Mismas transiciones que valida la API (TicketStatusTransitions). Primero la que avanza. */
export const NEXT_STATUSES: Record<TicketStatus, readonly TicketStatus[]> = {
  Open: ['InProgress', 'Closed'],
  InProgress: ['Resolved', 'Open'],
  Resolved: ['Closed', 'InProgress'],
  Closed: [],
};

/** Mismos límites que valida la API (FieldLimits). */
export const LIMITS = {
  title: { min: 5, max: 120 },
  description: { min: 10, max: 2000 },
  comment: { min: 2, max: 1000 },
  query: 200,
  page: 1_000_000,
} as const;

export interface Ticket {
  id: number;
  title: string;
  description: string;
  priority: TicketPriority;
  status: TicketStatus;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
}

export interface TicketComment {
  id: number;
  ticketId: number;
  text: string;
  createdAt: string;
  createdBy: string;
}

export interface Page<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
}

export interface TicketQuery {
  status?: TicketStatus;
  priority?: TicketPriority;
  q?: string;
  page: number;
  pageSize: number;
}

export interface NewTicket {
  title: string;
  description: string;
  priority: TicketPriority;
}
