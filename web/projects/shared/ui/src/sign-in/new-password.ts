import { Component, computed, inject, input, signal } from '@angular/core';
import { Problem } from '@erp/api';
import { TranslocoPipe, TranslocoService } from '@erp/texts';
import { Field } from '../field';

/** A new password, typed two times. */
@Component({
  selector: 'erp-new-password',
  imports: [Field, TranslocoPipe],
  template: `
    <erp-field
      name="password"
      type="password"
      autocomplete="new-password"
      [ltr]="true"
      [label]="label()"
      [error]="tooShort()"
      [(value)]="password"
    />
    <erp-field
      name="repeat"
      type="password"
      autocomplete="new-password"
      [ltr]="true"
      [label]="'new_password.repeat' | transloco"
      [error]="differs() ? ('new_password.differs' | transloco) : ''"
      [(value)]="repeat"
    />
  `,
  styles: `
    :host {
      display: grid;
      gap: 18px;
    }
  `,
})
export class NewPassword {
  private readonly texts = inject(TranslocoService);

  readonly label = input.required<string>();
  readonly fault = input<Problem | null>(null);

  protected readonly password = signal('');
  protected readonly repeat = signal('');
  /** Empty until the two are the same. */
  readonly value = computed(() => (this.password() === this.repeat() ? this.password() : ''));
  protected readonly differs = computed(
    () => this.repeat().length >= this.password().length && this.repeat() !== this.password(),
  );
  /** The server knows the shortest length, and says it in the fault. */
  protected readonly tooShort = computed(() => {
    const length = this.fault()?.fields?.['password']?.split(':')[1];
    return length === undefined ? '' : this.texts.translate('new_password.too_short', { length });
  });
}
