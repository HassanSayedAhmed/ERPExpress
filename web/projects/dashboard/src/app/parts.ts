import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { Problem, problemOf } from '@erp/api';
import { firstValueFrom } from 'rxjs';
import {
  Chips,
  CheckField,
  Confirm,
  Confirmation,
  DateField,
  Difference,
  Fault,
  Field,
  List,
  OtherReason,
  PageHead,
  Picked,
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
  imports: [Chips, CheckField, DateField, Fault, Field, List, PageHead, SelectField, State],
  template: `
    <erp-page-head
      [title]="'Shared parts'"
      purpose="Every part of the screens in one place"
      help="A screen is built from these parts, so all screens work the same way."
      example="the same date field is in an invoice and in a filter."
      [path]="['Developers', 'Shared parts']"
    >
      <span pageMark class="badge">Maadi branch</span>
      <button type="button" class="btn btn-primary" (click)="toast()">Primary action</button>
    </erp-page-head>
    <section aria-label="Questions">
      <div class="chips">
        <button type="button" class="btn btn-secondary" (click)="pay()">Ask to pay</button>
        <button type="button" class="btn btn-secondary" (click)="remove()">Ask to delete</button>
        <button type="button" class="btn btn-secondary" (click)="review()">Ask for a reason</button>
      </div>
      <output data-testid="answer">{{ answer() }}</output>
    </section>
    <section aria-label="Saving">
      <erp-fault [problem]="late()" [compare]="compare" (picked)="pick($event)" />
      <erp-field name="note" label="Note" [(value)]="note" />
      <div class="chips">
        <button type="button" class="btn btn-secondary" (click)="save()">Save the note</button>
      </div>
      <output data-testid="saved">{{ saved() }}</output>
    </section>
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
  private readonly confirm = inject(Confirm);
  private readonly http = inject(HttpClient);
  protected readonly answer = signal('');
  protected readonly choices = [
    { value: 'a', name: 'First' },
    { value: 'b', name: 'Second' },
  ];
  protected readonly note = signal('');
  protected readonly late = signal<Problem | null>(null);
  protected readonly saved = signal('');
  private version = 'first';
  private stored = '';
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

  protected pay(): Promise<void> {
    const money = (amount: string) => ({ amount, currency: 'EGP' });
    return this.ask({
      title: 'Show the customer data?',
      text: 'You will see the name, the phone and the address.',
      amounts: [
        { name: 'Order fee', money: money('15') },
        { name: 'Balance now', money: money('1240') },
        { name: 'Balance after', money: money('1225'), isTotal: true },
      ],
      undo: { isPossible: false, text: 'This cannot be undone, and the fee does not come back.' },
      yes: 'Show the data and pay EGP 15',
      no: 'No, wait for the customer',
    });
  }

  protected remove(): Promise<void> {
    return this.ask({
      title: 'Delete 3 products?',
      text: 'They leave your store and every open cart.',
      undo: { isPossible: true, text: 'You can bring them back within 30 days.' },
      yes: 'Delete 3 products',
      no: 'Keep them',
      isDanger: true,
    });
  }

  protected review(): Promise<void> {
    return this.ask({
      title: 'Put this company under review?',
      text: 'Its store stays open.',
      changes: [
        { name: 'State', from: 'Active', to: 'Under review' },
        { name: 'Store', to: 'Open as it is' },
      ],
      reason: {
        choices: [
          { value: 'complaints', name: 'Complaints of customers' },
          { value: OtherReason, name: 'Other' },
        ],
      },
      undo: { isPossible: true, text: 'You can lift the review at any time.' },
      yes: 'Put it under review',
      no: 'Go back',
      isDanger: true,
    });
  }

  /** The browser tests answer this address in the place of a server. */
  private async ask(question: Omit<Confirmation, 'run'>): Promise<void> {
    const isDone = await this.confirm.ask({
      ...question,
      run: (reason) => firstValueFrom(this.http.post('/api/app/test-confirm', { reason })),
    });
    this.answer.set(isDone ? 'done' : 'not done');
  }

  protected async save(): Promise<void> {
    try {
      const body = { note: this.note(), version: this.version };
      await firstValueFrom(this.http.post('/api/app/test-note', body));
      this.late.set(null);
      this.saved.set(`saved: ${this.note()}`);
    } catch (error) {
      this.late.set(problemOf(error));
    }
  }

  /** The way of each edit screen: read again, keep the new version, and show both. */
  protected readonly compare = async (): Promise<readonly Difference[]> => {
    const now = await firstValueFrom(
      this.http.get<{ note: string; version: string }>('/api/app/test-note'),
    );
    this.version = now.version;
    this.stored = now.note;
    return [{ name: 'Note', saved: now.note, yours: this.note() }];
  };

  protected async pick(picked: Picked): Promise<void> {
    if (picked === 'yours') {
      return this.save();
    }

    this.note.set(this.stored);
    this.late.set(null);
  }

  protected toast(): void {
    this.toasts.show({ text: 'Saved', kind: 'ok' });
  }
}
