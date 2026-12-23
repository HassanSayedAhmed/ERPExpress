import { Component, input, model } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Icon } from './icon';

let last = 0;

/** Label above, input, then one line of help or one error. */
@Component({
  selector: 'erp-field',
  imports: [FormsModule, Icon],
  template: `
    <div class="field" [class.is-error]="error()">
      <label class="field-label" [for]="id">{{ label() }}</label>
      <input
        class="input"
        [class.ltr]="ltr()"
        [id]="id"
        [name]="name()"
        [type]="type()"
        [attr.inputmode]="inputmode()"
        [attr.autocomplete]="autocomplete()"
        [attr.maxlength]="maxlength()"
        [attr.placeholder]="placeholder()"
        [attr.aria-invalid]="error() ? true : null"
        [attr.aria-describedby]="error() || help() ? id + '-msg' : null"
        [ngModelOptions]="{ standalone: true }"
        [(ngModel)]="value"
      />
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
export class Field {
  protected readonly id = `field-${++last}`;
  readonly label = input.required<string>();
  readonly name = input.required<string>();
  readonly value = model('');
  readonly error = input('');
  readonly help = input('');
  readonly type = input<'text' | 'password' | 'email' | 'tel'>('text');
  readonly inputmode = input<string | null>(null);
  readonly autocomplete = input<string | null>(null);
  readonly maxlength = input<number | null>(null);
  readonly placeholder = input<string | null>(null);
  /** For a phone, an email or a code. */
  readonly ltr = input(false);
}
