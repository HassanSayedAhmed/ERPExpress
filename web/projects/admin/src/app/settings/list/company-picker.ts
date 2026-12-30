import { Component, computed, inject, output, resource, signal } from '@angular/core';
import { faultKind } from '@erp/api';
import { Language, TranslocoPipe } from '@erp/texts';
import { Field, State } from '@erp/ui';
import { Company, SettingsApi } from '../api';
import { SettingWords } from '../words';

/** Finds the company whose values are shown. */
@Component({
  selector: 'app-company-picker',
  imports: [Field, State, TranslocoPipe],
  template: `
    <erp-field
      name="company"
      [label]="'settings.pick_company' | transloco"
      [placeholder]="'settings.company_example' | transloco"
      [(value)]="typed"
    />
    @if (found.hasValue()) {
      <ul>
        @for (company of found.value().companies; track company.tenantId) {
          <li>
            <button type="button" class="menu-item" (click)="picked.emit(company)">
              <b>{{ language.pick(company.name) }}</b>
              <span class="muted t-sm">{{ words.market(company.market, null) }}</span>
            </button>
          </li>
        } @empty {
          <li class="muted none">{{ 'settings.no_company' | transloco: { text: typed() } }}</li>
        }
      </ul>
    } @else if (fault(); as kind) {
      <erp-state [kind]="kind" (retry)="found.reload()" />
    } @else {
      <erp-state kind="loading" />
    }
  `,
  styles: `
    :host {
      display: grid;
      gap: 8px;
      max-width: 480px;
    }
    ul {
      margin: 0;
      padding: 8px;
      border: 1px solid var(--line);
      border-radius: var(--radius-md);
      background: var(--bg);
      list-style: none;
    }
    .none {
      padding: 8px;
    }
  `,
})
export class CompanyPicker {
  private readonly api = inject(SettingsApi);
  protected readonly language = inject(Language);
  protected readonly words = inject(SettingWords);
  readonly picked = output<Company>();

  protected readonly typed = signal('');
  protected readonly found = resource({
    params: () => this.typed().trim(),
    loader: async ({ params, abortSignal }) => {
      await pause(params ? 250 : 0, abortSignal);
      return this.api.places(params);
    },
  });
  protected readonly fault = computed(() => faultKind(this.found.error()));
}

/** Waits while a person types. The next letter stops it. */
export function pause(milliseconds: number, signal: AbortSignal): Promise<void> {
  return new Promise((done, stopped) => {
    const timer = setTimeout(done, milliseconds);
    signal.addEventListener('abort', () => {
      clearTimeout(timer);
      stopped(new DOMException('', 'AbortError'));
    });
  });
}
