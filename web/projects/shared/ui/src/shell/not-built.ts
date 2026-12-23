import { Component, computed, input } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { State } from '../state';

/** A page of the menu whose screen a later stage builds. It says so, and it never looks like a fault. */
@Component({
  selector: 'erp-not-built',
  imports: [State, TranslocoPipe],
  template: `
    <h1 class="t-h2">{{ name() | transloco }}</h1>
    <erp-state
      kind="empty"
      [title]="'not_built.title' | transloco"
      [text]="'not_built.text' | transloco"
    />
  `,
})
export class NotBuilt {
  /** From the address. */
  readonly group = input.required<string>();
  readonly item = input<string>();
  protected readonly name = computed(() => `nav.${this.group()}.${this.item() ?? 'name'}`);
}
