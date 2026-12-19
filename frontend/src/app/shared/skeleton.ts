import { Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-skeleton',
  template: `
    <div role="status" class="placeholder-glow p-3">
      <span class="visually-hidden">{{ label() }}</span>
      @for (line of lines(); track $index) {
        <span class="placeholder d-block rounded mb-3" [style.width.%]="line"></span>
      }
    </div>
  `,
})
export class Skeleton {
  readonly label = input('Cargando…');
  readonly rows = input(4);
  protected readonly lines = computed(() => Array.from({ length: this.rows() }, (_, i) => 95 - (i % 3) * 15));
}
