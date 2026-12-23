import { Component, inject, signal } from '@angular/core';
import { BreakpointObserver } from '@angular/cdk/layout';
import { toSignal } from '@angular/core/rxjs-interop';
import { TranslocoPipe } from '@erp/texts';
import { AccountMenu, Icon, Shell } from '@erp/ui';
import { map } from 'rxjs';
import { foot, groups } from './nav';

@Component({
  selector: 'app-shell',
  imports: [AccountMenu, Icon, Shell, TranslocoPipe],
  templateUrl: './shell.html',
  styles: `
    .note {
      display: flex;
      align-items: center;
      gap: 8px;
      min-height: 32px;
      padding: 4px 16px;
      border-block-end: 1px solid var(--inverse-line);
      background: var(--chrome-admin);
      color: var(--chrome-admin-ink);
      font: 600 13px/20px var(--font-ui);
    }
    .phone {
      display: grid;
      place-content: center;
      justify-items: center;
      gap: 16px;
      min-height: 100dvh;
      padding: 24px;
      text-align: center;
    }
  `,
})
export class AdminShell {
  protected readonly groups = groups;
  protected readonly foot = foot;
  /** The administration is for a large screen (001 Assumptions). */
  protected readonly isPhone = toSignal(
    inject(BreakpointObserver)
      .observe('(max-width: 767px)')
      .pipe(map((s) => s.matches)),
    { requireSync: true },
  );
  protected readonly copied = signal(false);

  protected async copy(): Promise<void> {
    await navigator.clipboard.writeText(location.href);
    this.copied.set(true);
  }
}
