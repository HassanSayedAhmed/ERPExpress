import { Component, computed, input, output } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { Icon, IconName } from './icon';

/** Instead of the content: empty, loading, a fault, no connection, or no permission (FR-050). */
@Component({
  selector: 'erp-state',
  imports: [Icon, TranslocoPipe],
  template: `
    @if (kind() === 'loading') {
      <div class="lines" role="status">
        <span class="sr">{{ 'state.loading' | transloco }}</span>
        @for (line of [1, 2, 3]; track line) {
          <div class="line" aria-hidden="true"></div>
        }
      </div>
    } @else {
      <div class="state" [class.err]="kind() === 'error'" [attr.role]="canRetry() ? 'alert' : null">
        <div class="ring"><erp-icon [name]="icon() ?? icons[kind()]" /></div>
        <h2 class="t-h3">{{ title() || ('state.' + kind() + '_title' | transloco) }}</h2>
        <p class="muted">{{ text() || ('state.' + kind() + '_text' | transloco) }}</p>
        <ng-content />
        @if (canRetry()) {
          <button type="button" class="btn btn-secondary" (click)="retry.emit()">
            {{ 'state.retry' | transloco }}
          </button>
        }
      </div>
    }
  `,
  styles: `
    .state {
      display: grid;
      justify-items: center;
      gap: var(--space-2);
      padding: var(--space-8) var(--space-4);
      text-align: center;
    }
    .ring {
      display: grid;
      place-items: center;
      width: 64px;
      height: 64px;
      border-radius: 50%;
      background: var(--surface-2);
      color: var(--ink-2);
    }
    .err .ring {
      background: var(--danger-soft);
      color: var(--danger);
    }
    p {
      max-width: 40ch;
    }
    .btn {
      margin-block-start: var(--space-3);
    }
    .lines {
      display: grid;
      gap: var(--space-4);
      padding: var(--space-6) 0;
      /* A fast answer never flashes. */
      animation: wait 300ms step-end;
    }
    @keyframes wait {
      from {
        visibility: hidden;
      }
    }
    .line {
      height: 16px;
      border-radius: var(--radius-sm);
      background: var(--skeleton);
      animation: pulse 1.4s ease-in-out infinite;
    }
    .line:last-child {
      width: 60%;
    }
    @keyframes pulse {
      50% {
        background: var(--skeleton-shine);
      }
    }
  `,
})
export class State {
  readonly kind = input.required<'empty' | 'loading' | 'error' | 'offline' | 'denied'>();
  readonly title = input('');
  readonly text = input('');
  readonly icon = input<IconName>();
  readonly retry = output();
  protected readonly canRetry = computed(
    () => this.kind() === 'error' || this.kind() === 'offline',
  );
  protected readonly icons: Record<string, IconName> = {
    empty: 'box',
    error: 'warning',
    offline: 'offline',
    denied: 'lock',
  };
}
