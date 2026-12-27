import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, inject } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { DialogFrame } from '../dialog';

export interface BulkResultData {
  done: number;
  /** The name of the record, and why it stayed as it was. */
  others: readonly { name: string; why: string | null }[];
}

/** After an action on many records when some of them were refused. The done ones stay done. */
@Component({
  selector: 'erp-bulk-result',
  imports: [DialogFrame, TranslocoPipe],
  template: `
    <erp-dialog [title]="'list.result_title' | transloco">
      <p>
        {{ 'list.result_text' | transloco: { done: data.done, others: data.others.length } }}
      </p>
      <ul>
        @for (record of data.others; track record.name) {
          <li>
            <bdi class="t-ui">{{ record.name }}</bdi>
            <span class="t-sm muted">{{ record.why ?? ('list.not_run' | transloco) }}</span>
          </li>
        }
      </ul>
      <button dialogActions type="button" class="btn btn-primary" (click)="ref.close()">
        {{ 'dialog.ok' | transloco }}
      </button>
    </erp-dialog>
  `,
  styles: `
    ul {
      display: grid;
      gap: 8px;
      margin: 0;
      padding: 0;
      list-style: none;
    }
    li {
      display: grid;
      padding: 8px 12px;
      border-radius: var(--radius-sm);
      background: var(--surface);
    }
  `,
})
export class BulkResult {
  protected readonly ref = inject(DialogRef);
  protected readonly data = inject<BulkResultData>(DIALOG_DATA);
}
