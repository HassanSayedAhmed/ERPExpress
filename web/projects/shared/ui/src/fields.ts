import { Component, input, model } from '@angular/core';
import { Icon } from './icon';

/** A value and its words, in the language of the page. */
export interface Choice {
  value: string;
  name: string;
}

let last = 0;

/** One choice from a list. The browser draws the open list, so it works on every phone. */
@Component({
  selector: 'erp-select',
  imports: [Icon],
  template: `
    <div class="field" [class.is-error]="error()">
      <label class="field-label" [for]="id">{{ label() }}</label>
      <div class="select">
        <select
          #box
          class="input"
          [id]="id"
          [disabled]="disabled()"
          [attr.aria-invalid]="error() ? true : null"
          [attr.aria-describedby]="error() || help() ? id + '-msg' : null"
          (change)="value.set(box.value)"
        >
          @if (placeholder()) {
            <option value="" [selected]="value() === ''">{{ placeholder() }}</option>
          }
          @for (choice of choices(); track choice.value) {
            <option [value]="choice.value" [selected]="choice.value === value()">
              {{ choice.name }}
            </option>
          }
        </select>
        <erp-icon name="down" class="small" />
      </div>
      @if (error()) {
        <div class="field-msg" role="alert" [id]="id + '-msg'">
          <erp-icon name="warning" class="small" /><span>{{ error() }}</span>
        </div>
      } @else if (help()) {
        <div class="field-msg" [id]="id + '-msg'">{{ help() }}</div>
      }
    </div>
  `,
})
export class SelectField {
  protected readonly id = `select-${++last}`;
  readonly label = input.required<string>();
  readonly choices = input.required<readonly Choice[]>();
  readonly value = model('');
  /** For «no choice». Without it, a value is always chosen. */
  readonly placeholder = input('');
  readonly error = input('');
  readonly help = input('');
  readonly disabled = input(false);
}

/** A few choices that are all on the screen. One of them, or many. Pressing a chosen one again takes it away. */
@Component({
  selector: 'erp-chips',
  template: `
    <div class="chips" role="group" [attr.aria-label]="label()">
      @for (choice of choices(); track choice.value) {
        <button
          type="button"
          class="chip"
          [attr.aria-pressed]="value().includes(choice.value)"
          (click)="press(choice.value)"
        >
          {{ choice.name }}
        </button>
      }
    </div>
  `,
})
export class Chips {
  readonly label = input.required<string>();
  readonly choices = input.required<readonly Choice[]>();
  readonly value = model<readonly string[]>([]);
  readonly many = input(false);
  /** One is always chosen, so pressing it again changes nothing. */
  readonly needed = input(false);

  protected press(value: string): void {
    if (this.needed() && this.value().includes(value) && this.value().length === 1) {
      return;
    }

    this.value.update((now) =>
      now.includes(value)
        ? now.filter((v) => v !== value)
        : this.many()
          ? [...now, value]
          : [value],
    );
  }
}

/** Yes or no: a box, or a switch for something that changes at once. */
@Component({
  selector: 'erp-check',
  template: `
    <label class="check">
      <input
        #box
        type="checkbox"
        [class.switch]="asSwitch()"
        [attr.role]="asSwitch() ? 'switch' : null"
        [checked]="value()"
        [disabled]="disabled()"
        [attr.aria-describedby]="help() ? id : null"
        (change)="value.set(box.checked)"
      />
      <span>
        {{ label() }}
        @if (help()) {
          <span class="t-sm muted help" [id]="id">{{ help() }}</span>
        }
      </span>
    </label>
  `,
  styles: `
    .help {
      display: block;
    }
  `,
})
export class CheckField {
  protected readonly id = `check-${++last}`;
  readonly label = input.required<string>();
  readonly value = model(false);
  readonly asSwitch = input(false);
  readonly help = input('');
  readonly disabled = input(false);
}
