import { CdkMenu, CdkMenuItem, CdkMenuItemRadio, CdkMenuTrigger } from '@angular/cdk/menu';
import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Session } from '@erp/api';
import { Language, TranslocoPipe } from '@erp/texts';
import { Icon } from '../icon';

/** The menu of the person, at the end of the header: language and sign-out. */
@Component({
  selector: 'erp-account-menu',
  imports: [CdkMenu, CdkMenuItem, CdkMenuItemRadio, CdkMenuTrigger, Icon, TranslocoPipe],
  template: `
    <button
      type="button"
      class="btn btn-ghost btn-icon"
      [cdkMenuTriggerFor]="menu"
      [attr.aria-label]="'shell.account' | transloco"
    >
      <erp-icon name="person" />
    </button>
    <ng-template #menu>
      <div class="menu" cdkMenu>
        <div role="group" [attr.aria-label]="'shell.language' | transloco">
          @for (lang of langs; track lang) {
            <button
              type="button"
              class="menu-item"
              cdkMenuItemRadio
              [lang]="lang"
              [cdkMenuItemChecked]="language.current() === lang"
              (cdkMenuItemTriggered)="language.use(lang)"
            >
              {{ lang === 'ar' ? 'العربية' : 'English' }}
              @if (language.current() === lang) {
                <erp-icon name="check" class="small" />
              }
            </button>
          }
        </div>
        <button type="button" class="menu-item" cdkMenuItem (cdkMenuItemTriggered)="signOut()">
          {{ 'shell.sign_out' | transloco }}
        </button>
      </div>
    </ng-template>
  `,
  // The icon ends where the page ends, not the empty edge of its button.
  styles: `
    :host {
      margin-inline-end: -8px;
    }
  `,
})
export class AccountMenu {
  private readonly session = inject(Session);
  private readonly router = inject(Router);
  protected readonly langs = ['ar', 'en'] as const;
  protected readonly language = inject(Language);

  protected async signOut(): Promise<void> {
    await this.session.signOut();
    await this.router.navigateByUrl('/sign-in');
  }
}
