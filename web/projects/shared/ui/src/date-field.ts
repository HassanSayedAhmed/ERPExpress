import { CdkTrapFocus } from '@angular/cdk/a11y';
import { CdkConnectedOverlay, CdkOverlayOrigin } from '@angular/cdk/overlay';
import { Component, computed, inject, input, linkedSignal, model, signal } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { Calendar } from './calendar';
import { Formats, readDay } from './formats';
import { Icon } from './icon';

let last = 0;

/** A day: typed in the box, or picked from the calendar. The value is text such as 2026-12-01, or empty. */
@Component({
  selector: 'erp-date',
  imports: [Calendar, CdkConnectedOverlay, CdkOverlayOrigin, CdkTrapFocus, Icon, TranslocoPipe],
  template: `
    <div class="field" [class.is-error]="problem()">
      <label class="field-label" [for]="id">{{ label() }}</label>
      <div class="with-button" cdkOverlayOrigin #origin="cdkOverlayOrigin">
        <input
          #box
          class="input"
          autocomplete="off"
          [id]="id"
          [value]="shown()"
          [attr.placeholder]="'date.example' | transloco"
          [attr.aria-invalid]="problem() ? true : null"
          [attr.aria-describedby]="problem() || help() ? id + '-msg' : null"
          (change)="read(box.value)"
        />
        <button
          #opener
          type="button"
          class="btn btn-ghost btn-icon"
          aria-haspopup="dialog"
          [attr.aria-expanded]="open()"
          [attr.aria-label]="('date.pick' | transloco) + ' · ' + label()"
          (click)="open.set(!open())"
        >
          <erp-icon name="calendar" />
        </button>
      </div>
      @if (problem(); as text) {
        <div class="field-msg" role="alert" [id]="id + '-msg'">
          <erp-icon name="warning" class="small" /><span>{{ text | transloco }}</span>
        </div>
      } @else if (help()) {
        <div class="field-msg" [id]="id + '-msg'">{{ help() }}</div>
      }
    </div>
    <ng-template
      cdkConnectedOverlay
      [cdkConnectedOverlayOrigin]="origin"
      [cdkConnectedOverlayOpen]="open()"
      [cdkConnectedOverlayPush]="true"
      [cdkConnectedOverlayViewportMargin]="8"
      (overlayOutsideClick)="open.set(false)"
      (detach)="open.set(false)"
      (overlayKeydown)="$event.key === 'Escape' && close(opener)"
    >
      <div class="menu" role="dialog" [attr.aria-label]="label()" cdkTrapFocus>
        <erp-calendar
          [value]="value()"
          [min]="min()"
          [max]="max()"
          (picked)="value.set($event); close(opener)"
        />
      </div>
    </ng-template>
  `,
  styles: `
    .with-button {
      position: relative;
    }
    .with-button .input {
      padding-inline-end: 48px;
    }
    .with-button .btn {
      position: absolute;
      inset-block-start: 2px;
      inset-inline-end: 2px;
    }
  `,
})
export class DateField {
  private readonly formats = inject(Formats);
  protected readonly id = `date-${++last}`;
  readonly label = input.required<string>();
  readonly value = model('');
  /** A key of the texts. */
  readonly error = input('');
  readonly help = input('');
  readonly min = input('');
  readonly max = input('');

  protected readonly open = signal(false);
  /** What the person typed when it is not a day. It stays in the box, so they can correct it. */
  private readonly wrong = linkedSignal<string, string>({
    source: this.value,
    computation: () => '',
  });
  protected readonly shown = computed(
    () => this.wrong() || (this.value() ? this.formats.date(this.value()) : ''),
  );
  protected readonly problem = computed(() =>
    this.wrong()
      ? readDay(this.wrong(), this.formats.today())
        ? 'date.outside'
        : 'date.wrong'
      : this.error(),
  );

  protected read(text: string): void {
    if (text === this.shown()) {
      return;
    }

    const day = readDay(text, this.formats.today());
    const fits =
      day !== null && (!this.min() || day >= this.min()) && (!this.max() || day <= this.max());
    this.value.set(fits ? day : '');
    this.wrong.set(fits ? '' : text.trim());
  }

  protected close(opener: HTMLElement): void {
    this.open.set(false);
    opener.focus();
  }
}
