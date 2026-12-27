import { Dialog, DialogRef } from '@angular/cdk/dialog';
import { ComponentType, createGlobalPositionStrategy } from '@angular/cdk/overlay';
import { Component, Injectable, Injector, inject, input } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { firstValueFrom } from 'rxjs';
import { Icon } from './icon';

let last = 0;

/** Opens a dialog, or a drawer from the end side of the page. The answer is undefined when the person closes it. */
@Injectable({ providedIn: 'root' })
export class Dialogs {
  private readonly dialogs = inject(Dialog);
  private readonly injector = inject(Injector);

  open<Answer, Data = unknown>(
    part: ComponentType<unknown>,
    data?: Data,
    asDrawer = false,
  ): Promise<Answer | undefined> {
    const position = createGlobalPositionStrategy(this.injector);
    return firstValueFrom(
      this.dialogs.open<Answer, Data>(part, {
        data,
        ariaLabelledBy: `dialog-${++last}`,
        ariaModal: true,
        panelClass: asDrawer ? 'drawer-pane' : 'dialog-pane',
        backdropClass: 'backdrop',
        positionStrategy: asDrawer
          ? position.top('0').end('0')
          : position.centerHorizontally().centerVertically(),
      }).closed,
    );
  }
}

/** The frame of each dialog and drawer: the title, the content, and the buttons with [dialogActions]. */
@Component({
  selector: 'erp-dialog',
  imports: [Icon, TranslocoPipe],
  template: `
    <header>
      <h2 [id]="ref.config.ariaLabelledBy">{{ title() }}</h2>
      <button
        type="button"
        class="btn btn-ghost btn-icon"
        [attr.aria-label]="'dialog.close' | transloco"
        (click)="ref.close()"
      >
        <erp-icon name="close" />
      </button>
    </header>
    <div class="dialog-body"><ng-content /></div>
    <footer><ng-content select="[dialogActions]" /></footer>
  `,
  host: { class: 'dialog' },
})
export class DialogFrame {
  protected readonly ref = inject(DialogRef);
  readonly title = input.required<string>();
}
