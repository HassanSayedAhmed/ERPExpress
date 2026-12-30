import { NgTemplateOutlet } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslocoPipe } from '@erp/texts';
import { filter, map } from 'rxjs';
import { Icon } from '../icon';
import { NavGroup } from './nav';

/** The frame of the two apps: header, side menu, and a bottom bar on a phone (SH-01 to SH-05, SH-15). */
@Component({
  selector: 'erp-shell',
  imports: [Icon, NgTemplateOutlet, RouterLink, RouterLinkActive, RouterOutlet, TranslocoPipe],
  templateUrl: './shell.html',
  styleUrl: './shell.css',
  host: { '[class.admin]': 'tone() === "admin"' },
})
export class Shell {
  private readonly router = inject(Router);

  readonly tone = input<'admin' | 'merchant'>('merchant');
  /** The start of every address, for example `/c/volt`. */
  readonly base = input('');
  readonly groups = input.required<readonly NavGroup[]>();
  readonly foot = input<readonly NavGroup[]>([]);

  protected readonly bar = computed(() => this.groups().filter((g) => g.inBar));
  private readonly url = toSignal(
    this.router.events.pipe(
      filter((e) => e instanceof NavigationEnd),
      map((e) => e.urlAfterRedirects),
    ),
    { initialValue: this.router.url },
  );

  protected isOpen(group: NavGroup): boolean {
    return this.url().startsWith(`${this.base()}/${group.key}`);
  }

  /** The bar shows «المزيد» as open for every page that has no place of its own in the bar. */
  protected readonly inMore = computed(
    () => !this.bar().some((g) => this.url().startsWith(`${this.base()}/${g.key}`)),
  );
}
