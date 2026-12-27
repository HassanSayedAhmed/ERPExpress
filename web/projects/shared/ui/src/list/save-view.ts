import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, inject, signal } from '@angular/core';
import { Problem, problemOf } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { DialogFrame } from '../dialog';
import { Field } from '../field';
import { CheckField } from '../fields';
import { Fault } from '../sign-in/fault';

export interface SaveViewData {
  title: string;
  name: string;
  shared: boolean;
  canShare: boolean;
  save: (name: string, shared: boolean) => Promise<void>;
}

/** The name of a saved view, and who sees it. It stays open when the server says no, such as for a name that is used. */
@Component({
  selector: 'erp-save-view',
  imports: [CheckField, DialogFrame, Fault, Field, TranslocoPipe],
  template: `
    <erp-dialog [title]="data.title | transloco">
      <erp-fault [problem]="fault()" />
      <form id="save-view" (submit)="save(); $event.preventDefault()">
        <erp-field
          name="view"
          [maxlength]="100"
          [label]="'list.view_name' | transloco"
          [help]="'list.view_help' | transloco"
          [(value)]="name"
        />
        @if (data.canShare) {
          <erp-check
            [label]="'list.view_share' | transloco"
            [help]="'list.view_share_help' | transloco"
            [(value)]="shared"
          />
        }
      </form>
      <button
        dialogActions
        form="save-view"
        class="btn btn-primary"
        [class.is-loading]="busy()"
        [disabled]="!name().trim()"
      >
        {{ 'list.view_keep' | transloco }}
      </button>
      <button dialogActions type="button" class="btn btn-ghost" (click)="ref.close()">
        {{ 'dialog.cancel' | transloco }}
      </button>
    </erp-dialog>
  `,
  styles: `
    form {
      display: grid;
      gap: 16px;
    }
  `,
})
export class SaveView {
  protected readonly ref = inject<DialogRef<boolean>>(DialogRef);
  protected readonly data = inject<SaveViewData>(DIALOG_DATA);
  protected readonly name = signal(this.data.name);
  protected readonly shared = signal(this.data.shared);
  protected readonly busy = signal(false);
  protected readonly fault = signal<Problem | null>(null);

  protected async save(): Promise<void> {
    if (this.busy() || !this.name().trim()) {
      return;
    }

    this.busy.set(true);
    this.fault.set(null);
    try {
      await this.data.save(this.name().trim(), this.shared());
      this.ref.close(true);
    } catch (error) {
      this.fault.set(problemOf(error));
    } finally {
      this.busy.set(false);
    }
  }
}
