import { Component, computed, effect, inject, input, resource } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Session, faultKind } from '@erp/api';
import { Language, TranslocoPipe } from '@erp/texts';
import { AuthFrame, Icon, State } from '@erp/ui';

/** The choice of the company after sign-in. A person with one company goes in at once. */
@Component({
  selector: 'app-companies',
  imports: [AuthFrame, Icon, RouterLink, State, TranslocoPipe],
  template: `
    <erp-auth-frame [app]="app()">
      <h1 class="t-h1">{{ 'companies.title' | transloco }}</h1>
      @if (companies.hasValue()) {
        @for (company of companies.value(); track company.code) {
          <a class="company" [routerLink]="['/c', company.code]">
            <span class="name">
              <b class="t-ui">{{ language.pick(company.name) }}</b>
              <span class="t-sm muted">{{ 'companies.' + company.way | transloco }}</span>
            </span>
            @if (company.status !== 'active') {
              <span class="badge" [class.warn]="company.status !== 'preparing'">{{
                'account.' + company.status + '.name' | transloco
              }}</span>
            }
            @if (company.environment === 'sandbox') {
              <span class="badge warn">{{ 'companies.sandbox' | transloco }}</span>
            }
            <erp-icon name="next" class="small flip" />
          </a>
        } @empty {
          <erp-state
            kind="empty"
            [title]="'companies.none' | transloco"
            [text]="'companies.none_text' | transloco"
          />
        }
      } @else if (fault(); as kind) {
        <erp-state [kind]="kind" (retry)="companies.reload()" />
      } @else {
        <erp-state kind="loading" />
      }
    </erp-auth-frame>
  `,
  styles: `
    .company {
      display: flex;
      align-items: center;
      gap: 12px;
      min-height: 64px;
      padding: 8px 16px;
      border: 1px solid var(--line);
      border-radius: var(--radius-md);
      text-decoration: none;
    }
    .company:hover {
      background: var(--surface);
    }
    .name {
      display: grid;
      flex: 1;
    }
  `,
})
export class Companies {
  private readonly session = inject(Session);
  private readonly router = inject(Router);
  protected readonly language = inject(Language);

  readonly app = input.required<string>();
  /** From the route: true only right after sign-in, so «كل شركاتك» still opens this page. */
  readonly enterOnlyOne = input(false);

  protected readonly companies = resource({ loader: () => this.session.myCompanies() });
  protected readonly fault = computed(() => faultKind(this.companies.error()));

  constructor() {
    effect(() => {
      const found = this.companies.hasValue() ? this.companies.value() : [];
      if (this.enterOnlyOne() && found.length === 1) {
        void this.router.navigate(['/c', found[0].code], { replaceUrl: true });
      }
    });
  }
}
