import { Component, inject, signal } from '@angular/core';
import {
  Chips,
  CheckField,
  DateField,
  Field,
  List,
  Row,
  SelectField,
  State,
  Toasts,
} from '@erp/ui';

/**
 * Every shared part on one page, with a list of samples. It is for the people who build the screens and for the browser
 * tests, so its words are not in the texts. It is not in the real build (app.routes.ts), and its list needs the API of
 * tests/Kits/SampleApi.
 */
@Component({
  selector: 'app-parts',
  imports: [Chips, CheckField, DateField, Field, List, SelectField, State],
  template: `
    <h1 class="t-h2">Shared parts</h1>
    <section aria-label="Fields">
      <erp-field name="text" label="Text" help="A line of help" [(value)]="text" />
      <erp-field name="wrong" label="Wrong" error="What is wrong" [(value)]="text" />
      <erp-select label="Select" placeholder="Nothing" [choices]="choices" [(value)]="one" />
      <erp-date label="Day" [(value)]="day" />
      <erp-date label="Day in December" min="2026-12-05" max="2026-12-20" [(value)]="december" />
      <erp-chips label="Chips" [many]="true" [choices]="choices" [(value)]="many" />
      <erp-check label="Box" help="A line of help" [(value)]="yes" />
      <erp-check label="Switch" [asSwitch]="true" [(value)]="yes" />
      <output data-testid="values">{{ values() }}</output>
      <div class="chips">
        <button type="button" class="btn btn-primary">Primary</button>
        <button type="button" class="btn btn-secondary">Secondary</button>
        <button type="button" class="btn btn-ghost">Ghost</button>
        <button type="button" class="btn btn-danger">Danger</button>
        <button type="button" class="btn btn-secondary" (click)="toast()">Toast</button>
      </div>
    </section>
    <section aria-label="Samples">
      <erp-list
        key="test_parcels"
        source="/api/app/test-parcels"
        emptyTitle="No parcels yet"
        emptyText="Every parcel is here, from the order to the door."
        [link]="link"
        [tones]="tones"
        [prepare]="prepare"
      >
        <div listEmpty class="chips">
          <button type="button" class="btn btn-primary">Add the first parcel</button>
          <button type="button" class="btn btn-secondary">Import from Excel</button>
        </div>
      </erp-list>
    </section>
    <section aria-label="States">
      <erp-state kind="denied" />
    </section>
  `,
  styles: `
    :host {
      display: grid;
      grid-template-columns: minmax(0, 1fr);
      gap: 24px;
    }
    output {
      overflow-wrap: anywhere;
    }
    section {
      display: grid;
      grid-template-columns: minmax(0, 1fr);
      gap: 16px;
      padding: 16px;
      border-radius: var(--radius-md);
      background: var(--bg);
    }
  `,
})
export class Parts {
  private readonly toasts = inject(Toasts);
  protected readonly choices = [
    { value: 'a', name: 'First' },
    { value: 'b', name: 'Second' },
  ];
  protected readonly text = signal('');
  protected readonly one = signal('');
  protected readonly many = signal<readonly string[]>([]);
  protected readonly day = signal('');
  protected readonly december = signal('');
  protected readonly yes = signal(false);
  protected readonly tones = {
    state: { new: 'info', on_the_way: 'warn', delivered: 'ok' },
  } as const;
  protected readonly link = (row: Row) => ['../sales', row.id];
  protected readonly prepare = () => Promise.resolve({ input: { note: 'done from the list' } });

  protected values(): string {
    return JSON.stringify({
      one: this.one(),
      many: this.many(),
      day: this.day(),
      december: this.december(),
      yes: this.yes(),
    });
  }

  protected toast(): void {
    this.toasts.show({ text: 'Saved', kind: 'ok' });
  }
}
