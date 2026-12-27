import { LiveAnnouncer } from '@angular/cdk/a11y';
import { createGlobalPositionStrategy, createOverlayRef } from '@angular/cdk/overlay';
import { ComponentPortal } from '@angular/cdk/portal';
import { Component, Injectable, Injector, inject, signal } from '@angular/core';
import { Icon, IconName } from './icon';

export interface Toast {
  text: string;
  kind?: 'ok' | 'err' | 'plain';
  /** Such as «تراجع» or «جرّب تاني». */
  action?: { name: string; run: () => void };
}

interface Shown extends Toast {
  id: number;
}

/** A short word about what happened: 4 seconds, or 6 when there is something to press. */
@Injectable({ providedIn: 'root' })
export class Toasts {
  private readonly injector = inject(Injector);
  private readonly voice = inject(LiveAnnouncer);
  private readonly timers = new Map<number, ReturnType<typeof setTimeout>>();
  private last = 0;
  private isOpen = false;
  readonly shown = signal<readonly Shown[]>([]);

  show(toast: Toast): void {
    if (!this.isOpen) {
      this.isOpen = true;
      createOverlayRef(this.injector, {
        panelClass: 'toasts-pane',
        positionStrategy: createGlobalPositionStrategy(this.injector)
          .bottom('24px')
          .centerHorizontally(),
      }).attach(new ComponentPortal(ToastList));
    }

    const shown = { ...toast, id: ++this.last };
    this.shown.update((all) => [...all.slice(-2), shown]);
    void this.voice.announce(toast.text, toast.kind === 'err' ? 'assertive' : 'polite');
    this.start(shown);
  }

  close(id: number): void {
    clearTimeout(this.timers.get(id));
    this.timers.delete(id);
    this.shown.update((all) => all.filter((t) => t.id !== id));
  }

  /** The time stops while the mouse or the keyboard is on it. */
  hold(id: number): void {
    clearTimeout(this.timers.get(id));
  }

  start(toast: Shown): void {
    this.hold(toast.id);
    this.timers.set(
      toast.id,
      setTimeout(() => this.close(toast.id), toast.action ? 6000 : 4000),
    );
  }
}

@Component({
  selector: 'erp-toasts',
  imports: [Icon],
  template: `
    @for (toast of toasts.shown(); track toast.id) {
      <div
        class="toast"
        [class]="toast.kind"
        (mouseenter)="toasts.hold(toast.id)"
        (mouseleave)="toasts.start(toast)"
        (focusin)="toasts.hold(toast.id)"
        (focusout)="toasts.start(toast)"
      >
        <erp-icon [name]="icons[toast.kind ?? 'plain']" />
        <span>{{ toast.text }}</span>
        @if (toast.action; as action) {
          <button type="button" (click)="toasts.close(toast.id); action.run()">
            {{ action.name }}
          </button>
        }
      </div>
    }
  `,
  styles: `
    :host {
      display: grid;
      gap: 8px;
      justify-items: center;
    }
  `,
})
class ToastList {
  protected readonly toasts = inject(Toasts);
  protected readonly icons: Record<string, IconName> = {
    ok: 'check',
    err: 'warning',
    plain: 'info',
  };
}
