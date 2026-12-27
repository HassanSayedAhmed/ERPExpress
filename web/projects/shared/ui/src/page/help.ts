import { CdkConnectedOverlay, CdkOverlayOrigin } from '@angular/cdk/overlay';
import { Component, ElementRef, input, signal, viewChild } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { Icon } from '../icon';

/**
 * «?» beside a title, a field or a number: what it is, and one example with real numbers (UX §8). «اعرف أكتر» joins it
 * with the help centre: a link that leads nowhere is not shown.
 */
@Component({
  selector: 'erp-help',
  imports: [CdkConnectedOverlay, CdkOverlayOrigin, Icon, TranslocoPipe],
  template: `
    <button
      #opener
      type="button"
      class="btn btn-ghost btn-icon"
      cdkOverlayOrigin
      #origin="cdkOverlayOrigin"
      aria-haspopup="dialog"
      [attr.aria-expanded]="open()"
      [attr.aria-label]="label() || ('help.what' | transloco: { name: name() })"
      (click)="open.set(!open())"
    >
      <erp-icon name="help" />
    </button>
    <ng-template
      cdkConnectedOverlay
      [cdkConnectedOverlayOrigin]="origin"
      [cdkConnectedOverlayOpen]="open()"
      [cdkConnectedOverlayPush]="true"
      [cdkConnectedOverlayViewportMargin]="8"
      (attach)="focus()"
      (overlayOutsideClick)="leave($event)"
      (detach)="open.set(false)"
      (overlayKeydown)="key($event)"
    >
      <div #box class="help" role="dialog" tabindex="-1" [attr.aria-label]="name()">
        <b class="t-ui">{{ name() }}</b>
        <p>{{ text() }}</p>
        <p class="example">{{ 'help.example' | transloco: { text: example() } }}</p>
      </div>
    </ng-template>
  `,
  styles: `
    .btn {
      color: var(--ink-2);
    }
    .help {
      display: grid;
      gap: 8px;
      max-width: min(360px, calc(100vw - 16px));
      padding: 16px;
      border: 1px solid var(--line);
      border-radius: var(--radius-lg);
      background: var(--bg);
      box-shadow: var(--shadow-pop);
      font: 400 14px/22px var(--font-ui);
    }
    p {
      margin: 0;
    }
    .example {
      padding: 8px 12px;
      border-radius: var(--radius-md);
      background: var(--surface);
      color: var(--ink-2);
    }
  `,
})
export class Help {
  /** Of the thing that it explains. */
  readonly name = input.required<string>();
  readonly text = input.required<string>();
  /** With real numbers, without «مثال»: the part writes it. */
  readonly example = input.required<string>();
  /** For a screen reader, when «إيه ده؟» with the name is not right. */
  readonly label = input('');

  protected readonly open = signal(false);
  private readonly opener = viewChild.required<ElementRef<HTMLElement>>('opener');
  private readonly box = viewChild<ElementRef<HTMLElement>>('box');

  /** A screen reader reads the words when the keyboard is on them. */
  protected focus(): void {
    setTimeout(() => this.box()?.nativeElement.focus());
  }

  /** Nothing in it takes the keyboard, so Tab goes back to «?» and not to the end of the page. */
  protected key(event: KeyboardEvent): void {
    if (event.key === 'Escape' || event.key === 'Tab') {
      event.preventDefault();
      this.open.set(false);
      this.opener().nativeElement.focus();
    }
  }

  /** «?» itself closes it with its own click. */
  protected leave(event: MouseEvent): void {
    if (!this.opener().nativeElement.contains(event.target as Node)) {
      this.open.set(false);
    }
  }
}
