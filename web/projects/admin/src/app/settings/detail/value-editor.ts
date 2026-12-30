import { Component, computed, inject, input, model } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { CheckField, Chips, Field, SelectField } from '@erp/ui';
import { Json, Kind, Range, Shape } from '../api';
import { SettingWords, Unlimited, readNumber } from '../words';

/** The kinds that can be typed here. A list, a schedule and an object have editors of their own (T264). */
export const typedKinds: readonly Kind[] = [
  'switch',
  'limit',
  'number',
  'amount',
  'choice',
  'multi_choice',
  'text',
];

/** What a person typed, before it is a value. Null while nothing was touched. */
export type Typed = string | boolean | readonly string[] | null;

/** One field for each kind of setting (FR-005). */
@Component({
  selector: 'app-value-editor',
  imports: [CheckField, Chips, Field, SelectField, TranslocoPipe],
  template: `
    @switch (kind()) {
      @case ('switch') {
        <div class="field">
          <span class="field-label" aria-hidden="true">{{ label() }}</span>
          <erp-chips
            [label]="label()"
            [choices]="onOff()"
            [needed]="true"
            [value]="[now() === true ? 'on' : 'off']"
            (valueChange)="typed.set($event[0] === 'on')"
          />
        </div>
      }
      @case ('choice') {
        <erp-select
          [label]="label()"
          [choices]="choices()"
          [value]="text()"
          [error]="error()"
          (valueChange)="typed.set($event)"
        />
      }
      @case ('multi_choice') {
        <div class="field">
          <span class="field-label" aria-hidden="true">{{ label() }}</span>
          <erp-chips
            [label]="label()"
            [choices]="choices()"
            [many]="true"
            [value]="many()"
            (valueChange)="typed.set($event)"
          />
        </div>
      }
      @default {
        @if (now() !== unlimited) {
          <erp-field
            name="value"
            [label]="label()"
            [inputmode]="kind() === 'text' ? null : 'decimal'"
            [value]="text()"
            [error]="error()"
            [help]="help()"
            (valueChange)="typed.set($event)"
          />
        }
        @if (kind() === 'limit' && (range().allowUnlimited || now() === unlimited)) {
          <erp-check
            [label]="'settings.unlimited' | transloco"
            [value]="now() === unlimited"
            (valueChange)="typed.set($event ? unlimited : '')"
          />
        }
      }
    }
  `,
  styles: `
    :host {
      display: grid;
      gap: 8px;
    }
  `,
})
export class ValueEditor {
  protected readonly words = inject(SettingWords);
  protected readonly unlimited = Unlimited;
  readonly kind = input.required<Kind | null>();
  readonly shape = input.required<Shape | null>();
  readonly range = input.required<Range>();
  readonly label = input.required<string>();
  readonly help = input('');
  readonly error = input('');
  /** What is saved now, or what is in force when this place has nothing of its own. */
  readonly saved = input.required<Json>();
  readonly typed = model<Typed>(null);

  protected readonly onOff = computed(() => [
    { value: 'on', name: this.words.say('on') },
    { value: 'off', name: this.words.say('off') },
  ]);
  protected readonly choices = computed(() =>
    (this.shape()?.choices ?? [])
      .filter((c) => this.range().choices?.includes(c.value) !== false || c.value === this.saved())
      .map((c) => ({ value: c.value, name: this.words.pick(c.name) || c.value })),
  );
  protected readonly now = computed<Json>(() => this.typed() ?? this.saved());
  protected readonly text = computed(() => {
    const now = this.now();
    return typeof now === 'object' && now !== null && 'amount' in now
      ? String(now['amount'] as string)
      : now === null
        ? ''
        : String(now as string);
  });
  protected readonly many = computed(() => {
    const now = this.now();
    return Array.isArray(now) ? now.map(String) : [];
  });
}

/** The value that was typed, or null when it is not one yet. */
export function valueOf(kind: Kind | null, typed: Typed, saved: Json): Json {
  switch (kind) {
    case 'limit':
    case 'number':
      return typed === Unlimited ? typed : readNumber(String(typed));
    case 'amount': {
      const amount = readNumber(String(typed));
      const currency = (saved as { currency?: string } | null)?.currency;
      return amount === null || !currency ? null : { amount: String(amount), currency };
    }
    case 'text':
      return String(typed).trim() || null;
    default:
      return typed;
  }
}
