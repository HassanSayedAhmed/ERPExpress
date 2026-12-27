import { Component, input } from '@angular/core';
import { CompanyAccess } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { Icon } from '@erp/ui';

/**
 * The state of the account on every page. The shell shows it when it is not «شغال» (SH-18, FR-003). The unpaid state of
 * a service is another thing: it is on the group of that service (T133). The reason comes from the server for the owner
 * only.
 */
@Component({
  selector: 'app-account-state',
  imports: [Icon, TranslocoPipe],
  template: `
    <div
      class="banner"
      role="status"
      [class.warn]="company().status !== 'preparing'"
      [class.info]="company().status === 'preparing'"
    >
      <erp-icon [name]="company().status === 'preparing' ? 'info' : 'warning'" />
      <div>
        <b>{{ 'account.' + company().status + '.title' | transloco }}</b> ·
        {{ 'account.' + company().status + '.text' | transloco }}
        @if (company().statusReason; as reason) {
          <details>
            <summary>{{ 'account.why' | transloco }}</summary>
            <p>
              <bdi>{{ reason }}</bdi>
            </p>
          </details>
        }
      </div>
    </div>
  `,
  styles: `
    :host {
      display: contents;
    }
    summary {
      display: inline-flex;
      align-items: center;
      min-height: 44px;
      margin-block: -8px;
      font-weight: 500;
      text-decoration: underline;
      text-underline-offset: 3px;
      cursor: pointer;
    }
    p {
      margin: 0;
      overflow-wrap: anywhere;
      white-space: pre-line;
    }
  `,
})
export class AccountState {
  readonly company = input.required<CompanyAccess>();
}
