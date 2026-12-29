import { CdkMenu, CdkMenuItem, CdkMenuTrigger } from '@angular/cdk/menu';
import { Component, DestroyRef, computed, effect, inject, input, resource } from '@angular/core';
import { Router } from '@angular/router';
import { CurrentCompany, Session, faultKind } from '@erp/api';
import { Settings } from '@erp/config';
import { Language, TranslocoPipe } from '@erp/texts';
import { AccountMenu, Icon, Shell, State } from '@erp/ui';
import { AccountState } from './account-state';
import { foot, groups } from './nav';

/**
 * The frame of one company. The search, «جديد», «مستنياك», the notifications, the wallet and the branch join the header
 * with their services: a button that does nothing is not shown.
 */
@Component({
  selector: 'app-shell',
  imports: [
    AccountState,
    AccountMenu,
    CdkMenu,
    CdkMenuItem,
    CdkMenuTrigger,
    Icon,
    Shell,
    State,
    TranslocoPipe,
  ],
  templateUrl: './shell.html',
  styles: `
    .mark {
      display: grid;
      place-items: center;
      flex: none;
      width: 32px;
      height: 32px;
      border-radius: 8px;
      background: var(--accent);
      color: var(--on-accent);
      font: 700 16px/1 var(--font-ui);
    }
    /* The mark of the company is over the icons of the menu. */
    .btn-ghost {
      margin-inline-start: -8px;
      padding-inline: 7px;
    }
    .banners {
      display: grid;
      gap: 8px;
    }
  `,
})
export class CompanyShell {
  private readonly session = inject(Session);
  private readonly current = inject(CurrentCompany);
  private readonly router = inject(Router);
  private readonly settings = inject(Settings);
  protected readonly language = inject(Language);

  /** From the address. */
  readonly company = input.required<string>();

  protected readonly groups = groups;
  protected readonly foot = foot;
  protected readonly companies = resource({ loader: () => this.session.myCompanies() });
  protected readonly fault = computed(() => faultKind(this.companies.error()));
  protected readonly mine = computed(() =>
    this.companies.hasValue()
      ? this.companies.value().find((c) => c.code === this.company())
      : undefined,
  );
  protected readonly others = computed(() =>
    this.companies.hasValue()
      ? this.companies.value().filter((c) => c.code !== this.company())
      : [],
  );
  protected readonly until = computed(() => {
    const until = this.mine()?.until;
    return until
      ? new Intl.DateTimeFormat(`${this.language.current()}-u-nu-latn`, {
          dateStyle: 'medium',
          timeStyle: 'short',
        }).format(new Date(until))
      : null;
  });

  constructor() {
    effect(() => this.current.code.set(this.company()));
    // Only for a company of this person. Another one shows «مش شركتك», and has no settings to ask for.
    effect(() => this.settings.open(this.mine()?.code ?? null));
    inject(DestroyRef).onDestroy(() => this.settings.open(null));
    effect(() => {
      const company = this.mine();
      if (company) {
        this.current.timeZone.set(company.timeZone);
      }
    });
  }

  protected open(code: string): Promise<boolean> {
    return this.router.navigate(['/c', code]);
  }

  protected all(): Promise<boolean> {
    return this.router.navigateByUrl('/companies');
  }
}
