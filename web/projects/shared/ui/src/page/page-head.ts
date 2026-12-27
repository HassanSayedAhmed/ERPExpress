import { Component, input } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { Help } from './help';

/**
 * The top of every screen: what this is, what you can do here, and what is next (FR-044, UX rule 5). The purpose and the
 * help are required, so a screen cannot forget them. Inside it goes the one primary action, and `pageMark` for a mark
 * beside the title, such as the branch.
 *
 * `<erp-page-head [title]="…" [purpose]="…" [help]="…" [example]="…"><button class="btn btn-primary">…</button>`
 */
@Component({
  selector: 'erp-page-head',
  imports: [Help, TranslocoPipe],
  template: `
    @if (path().length > 0) {
      <nav class="t-caption muted" [attr.aria-label]="'page.path' | transloco">
        {{ path().join(' › ') }}
      </nav>
    }
    <div class="row">
      <div class="words">
        <div class="title">
          <h1 class="t-h1">{{ title() }}</h1>
          <erp-help
            [name]="title()"
            [label]="'page.what' | transloco"
            [text]="help()"
            [example]="example()"
          />
          <ng-content select="[pageMark]" />
        </div>
        <p class="t-sm muted">{{ purpose() }}</p>
      </div>
      <ng-content />
    </div>
  `,
  styles: `
    :host {
      display: grid;
      gap: 4px;
    }
    .row,
    .title {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 8px;
    }
    .row {
      gap: 12px;
    }
    .words {
      flex: 1 1 280px;
      min-width: 0;
    }
    h1,
    p {
      margin: 0;
    }
  `,
})
export class PageHead {
  readonly title = input.required<string>();
  /** One sentence about the outcome. */
  readonly purpose = input.required<string>();
  readonly help = input.required<string>();
  readonly example = input.required<string>();
  /** Where the page is, from the group of the menu to the page itself. */
  readonly path = input<readonly string[]>([]);
}
