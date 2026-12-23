import { Component, input } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { LanguageButton } from '../language-button';

/** The frame of every page before the shell. */
@Component({
  selector: 'erp-auth-frame',
  imports: [LanguageButton, TranslocoPipe],
  template: `
    <header class="top">
      <b class="t-ui">{{ 'app.' + app() | transloco }}</b>
      <erp-language-button />
    </header>
    <main class="card"><ng-content /></main>
  `,
  styles: `
    :host {
      display: grid;
      grid-template-rows: auto 1fr;
      min-height: 100dvh;
      background: var(--surface);
    }
    :host(.admin) {
      background: var(--chrome-admin);
    }
    :host(.admin) .top {
      color: var(--chrome-admin-ink);
    }
    .top {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 8px 16px;
    }
    .card {
      display: grid;
      align-content: start;
      gap: 20px;
      width: min(440px, 100%);
      margin: 0 auto;
      padding: 24px 16px;
      background: var(--bg);
    }
    @media (min-width: 640px) {
      .card {
        align-self: start;
        margin-block: 6vh;
        padding: 32px;
        border-radius: var(--radius-lg);
        box-shadow: var(--shadow-1);
      }
    }
  `,
  host: { '[class.admin]': 'app() === "admin"' },
})
export class AuthFrame {
  readonly app = input.required<string>();
}
