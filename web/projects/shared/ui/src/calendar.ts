import {
  Component,
  ElementRef,
  Injector,
  afterNextRender,
  computed,
  inject,
  input,
  linkedSignal,
  output,
} from '@angular/core';
import { Directionality } from '@angular/cdk/bidi';
import { TranslocoPipe } from '@erp/texts';
import { Formats, addDays, addMonths } from './formats';
import { Icon } from './icon';

/** One month. The arrows of the keyboard move by day and week, Page Up and Page Down by month. */
@Component({
  selector: 'erp-calendar',
  imports: [Icon, TranslocoPipe],
  template: `
    <div class="head">
      <button
        type="button"
        class="btn btn-ghost btn-icon"
        [attr.aria-label]="'date.month_before' | transloco"
        (click)="at.set(move(at(), -1))"
      >
        <erp-icon name="next" class="back" />
      </button>
      <b class="t-ui" aria-live="polite">{{ formats.month(at()) }}</b>
      <button
        type="button"
        class="btn btn-ghost btn-icon"
        [attr.aria-label]="'date.month_after' | transloco"
        (click)="at.set(move(at(), 1))"
      >
        <erp-icon name="next" class="flip" />
      </button>
    </div>
    <table role="grid" [attr.aria-label]="formats.month(at())">
      <thead>
        <tr>
          @for (day of formats.weekdays(); track day.long) {
            <th scope="col" [attr.aria-label]="day.long">{{ day.short }}</th>
          }
        </tr>
      </thead>
      <tbody>
        @for (week of weeks(); track week[0]) {
          <tr>
            @for (day of week; track day) {
              <td role="gridcell" [attr.aria-selected]="day === value()">
                <button
                  type="button"
                  class="num"
                  [class.other]="day.slice(0, 7) !== at().slice(0, 7)"
                  [attr.data-day]="day"
                  [attr.aria-label]="formats.date(day)"
                  [attr.aria-current]="day === today ? 'date' : null"
                  [disabled]="!fits(day)"
                  [tabIndex]="day === at() ? 0 : -1"
                  (click)="picked.emit(day)"
                  (keydown)="key($event)"
                >
                  {{ +day.slice(8) }}
                </button>
              </td>
            }
          </tr>
        }
      </tbody>
    </table>
  `,
  styles: `
    :host {
      display: block;
      width: 324px;
      max-width: 100%;
    }
    .head {
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
    :host-context([dir='ltr']) .back {
      transform: scaleX(-1);
    }
    table {
      width: 100%;
      border-collapse: collapse;
      table-layout: fixed;
    }
    th {
      height: 32px;
      color: var(--ink-2);
      font: 500 13px/20px var(--font-ui);
    }
    td {
      padding: 0;
      text-align: center;
    }
    td button {
      width: 100%;
      height: 44px;
      border: 0;
      border-radius: var(--radius-sm);
      background: none;
      cursor: pointer;
    }
    td button:hover {
      background: var(--surface);
    }
    td button.other {
      color: var(--ink-3);
    }
    td button[aria-current] {
      font-weight: 700;
      text-decoration: underline;
      text-underline-offset: 4px;
    }
    td[aria-selected='true'] button {
      background: var(--primary);
      color: var(--on-primary);
    }
    td button:disabled {
      color: var(--ink-3);
      text-decoration: line-through;
      cursor: not-allowed;
    }
  `,
})
export class Calendar {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  private readonly direction = inject(Directionality);
  protected readonly formats = inject(Formats);
  protected readonly today = this.formats.today();
  protected readonly move = addMonths;

  readonly value = input<string>('');
  readonly min = input<string>('');
  readonly max = input<string>('');
  readonly picked = output<string>();

  /** The day that has the keyboard. Its month is on the screen. */
  protected readonly at = linkedSignal(() => this.value() || this.today);
  protected readonly weeks = computed(() => {
    const first = `${this.at().slice(0, 7)}-01`;
    const before = (new Date(`${first}T00:00:00Z`).getUTCDay() - this.formats.weekStart + 7) % 7;
    const start = addDays(first, -before);
    return [0, 1, 2, 3, 4, 5].map((week) =>
      [0, 1, 2, 3, 4, 5, 6].map((day) => addDays(start, week * 7 + day)),
    );
  });

  constructor() {
    afterNextRender(() => this.focus());
  }

  protected fits(day: string): boolean {
    return (!this.min() || day >= this.min()) && (!this.max() || day <= this.max());
  }

  protected key(event: KeyboardEvent): void {
    const forward = this.direction.value === 'rtl' ? 'ArrowLeft' : 'ArrowRight';
    const back = this.direction.value === 'rtl' ? 'ArrowRight' : 'ArrowLeft';
    const inWeek = this.weeks()
      .find((week) => week.includes(this.at()))
      ?.indexOf(this.at());
    const steps: Record<string, () => string> = {
      [forward]: () => addDays(this.at(), 1),
      [back]: () => addDays(this.at(), -1),
      ArrowDown: () => addDays(this.at(), 7),
      ArrowUp: () => addDays(this.at(), -7),
      Home: () => addDays(this.at(), -(inWeek ?? 0)),
      End: () => addDays(this.at(), 6 - (inWeek ?? 0)),
      PageUp: () => addMonths(this.at(), event.shiftKey ? -12 : -1),
      PageDown: () => addMonths(this.at(), event.shiftKey ? 12 : 1),
    };
    if (!(event.key in steps)) {
      return;
    }

    event.preventDefault();
    const day = steps[event.key]();
    this.at.set(this.fits(day) ? day : day < this.at() ? this.min() : this.max());
    afterNextRender(() => this.focus(), { injector: this.injector });
  }

  private focus(): void {
    this.host.nativeElement.querySelector<HTMLElement>(`[data-day="${this.at()}"]`)?.focus();
  }
}
