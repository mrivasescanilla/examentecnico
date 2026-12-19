import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  template: `
    <nav class="d-flex justify-content-between align-items-center gap-2" aria-label="Paginación">
      <button type="button" class="btn btn-outline-primary" [disabled]="page() <= 1"
        (click)="pageChange.emit(page() - 1)">Anterior</button>
      <span>Página {{ page() }} de {{ totalPages() }}</span>
      <button type="button" class="btn btn-outline-primary" [disabled]="page() >= totalPages()"
        (click)="pageChange.emit(page() + 1)">Siguiente</button>
    </nav>
  `,
})
export class Pagination {
  readonly page = input.required<number>();
  readonly totalPages = input.required<number>();
  readonly pageChange = output<number>();
}
