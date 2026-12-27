import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslocoPipe } from '@erp/texts';
import { Icon } from '../icon';
import { PageHead } from '../page/page-head';
import { NavGroup } from './nav';

/** «المزيد» on a phone: every group with one line about it (SH-05). */
@Component({
  selector: 'erp-more',
  imports: [Icon, PageHead, RouterLink, TranslocoPipe],
  template: `
    <erp-page-head
      [title]="'nav.more' | transloco"
      [purpose]="'more.purpose' | transloco"
      [help]="'more.help' | transloco"
      [example]="'more.example' | transloco"
    />
    <nav [attr.aria-label]="'nav.more' | transloco">
      @for (group of groups(); track group.key) {
        <a [routerLink]="['../' + group.key]">
          <erp-icon [name]="group.icon" />
          <span class="words">
            <b class="t-ui">{{ 'nav.' + group.key + '.name' | transloco }}</b>
            <span class="t-sm muted">{{ 'nav.' + group.key + '.about' | transloco }}</span>
          </span>
          <erp-icon name="next" class="small flip" />
        </a>
      }
    </nav>
  `,
  styles: `
    :host,
    nav {
      display: grid;
      gap: 8px;
    }
    a {
      display: flex;
      align-items: center;
      gap: 12px;
      min-height: 64px;
      padding: 8px 12px;
      border-radius: var(--radius-md);
      background: var(--bg);
      text-decoration: none;
    }
    .words {
      display: grid;
      flex: 1;
    }
  `,
})
export class More {
  /** From the route. */
  readonly groups = input.required<readonly NavGroup[]>();
}
