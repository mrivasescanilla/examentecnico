import { Component, computed, input } from '@angular/core';
import { PRIORITY_LABELS, STATUS_LABELS, TicketPriority, TicketStatus } from '../core/models';

@Component({
  selector: 'app-status-badge',
  template: `<span class="badge" [class]="style()">{{ label() }}</span>`,
})
export class StatusBadge {
  readonly status = input.required<TicketStatus>();
  protected readonly label = computed(() => STATUS_LABELS[this.status()]);
  protected readonly style = computed(
    () =>
      ({
        Open: 'text-bg-primary',
        InProgress: 'text-bg-warning',
        Resolved: 'text-bg-success',
        Closed: 'text-bg-secondary',
      })[this.status()],
  );
}

/** Barras de nivel más texto: la prioridad se distingue sin depender del color. */
@Component({
  selector: 'app-priority-badge',
  template: `
    <span class="text-nowrap" [class]="{ 'fw-semibold': level() > 2, 'text-danger-emphasis': level() === 4 }">
      <span class="bars" aria-hidden="true">
        @for (bar of [1, 2, 3, 4]; track bar) {
          <i [class.on]="bar <= level()" [style.height.px]="3 + bar * 2.5"></i>
        }
      </span>
      {{ label() }}
    </span>
  `,
  styles: `
    .bars { display: inline-flex; align-items: flex-end; gap: 2px; margin-right: 0.35rem; }
    i { width: 4px; border-radius: 1px; background: #ccd6da; }
    i.on { background: currentColor; }
  `,
})
export class PriorityBadge {
  readonly priority = input.required<TicketPriority>();
  protected readonly label = computed(() => PRIORITY_LABELS[this.priority()]);
  protected readonly level = computed(() => ({ Low: 1, Medium: 2, High: 3, Critical: 4 })[this.priority()]);
}
