import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, inject } from '@angular/core';
import { TranslocoPipe } from '@erp/texts';
import { DialogFrame } from './dialog';
import { Formats } from './formats';

/** One field in words, as the screen shows it. Empty text is a field without a value. */
export interface Difference {
  name: string;
  saved: string;
  yours: string;
}

export type Picked = 'saved' | 'yours';

export interface Compare {
  by: string;
  at: string;
  differences: readonly Difference[];
}

/** «اعرض الفرق»: what another person saved, beside what this person typed. Closing it changes nothing. */
@Component({
  selector: 'erp-compare',
  imports: [DialogFrame, TranslocoPipe],
  template: `
    <erp-dialog [title]="'saved_first.title' | transloco">
      <p class="muted">
        {{
          'saved_first.' + (data.by ? 'by' : 'by_someone')
            | transloco: { by: data.by, ago: formats.time(data.at) }
        }}
      </p>
      @for (field of data.differences; track field.name) {
        <section>
          <h3 class="t-ui">{{ field.name }}</h3>
          <dl>
            <div>
              <dt class="muted">{{ 'saved_first.saved' | transloco }}</dt>
              <dd>
                <bdi>{{ field.saved || ('saved_first.empty' | transloco) }}</bdi>
              </dd>
            </div>
            <div class="yours">
              <dt class="muted">{{ 'saved_first.yours' | transloco }}</dt>
              <dd>
                <bdi>{{ field.yours || ('saved_first.empty' | transloco) }}</bdi>
              </dd>
            </div>
          </dl>
        </section>
      } @empty {
        <p>{{ 'saved_first.same' | transloco }}</p>
      }
      <div dialogActions class="buttons">
        @if (data.differences.length) {
          <button type="button" class="btn btn-primary" (click)="ref.close('yours')">
            {{ 'saved_first.keep_yours' | transloco }}
          </button>
        }
        <button type="button" class="btn btn-secondary" (click)="ref.close('saved')">
          {{ 'saved_first.take_saved' | transloco }}
        </button>
      </div>
    </erp-dialog>
  `,
  styles: `
    p,
    h3,
    dl,
    dd {
      margin: 0;
    }
    section {
      display: grid;
      gap: 8px;
    }
    dl {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(min(100%, 200px), 1fr));
      gap: 8px;
    }
    dl > div {
      padding: 8px 12px;
      border: 1px solid var(--line);
      border-radius: var(--radius-md);
      background: var(--surface);
    }
    dl > .yours {
      background: var(--bg);
    }
    dd {
      overflow-wrap: anywhere;
      white-space: pre-line;
    }
    .buttons {
      display: flex;
      flex-wrap: wrap;
      flex: 1;
      gap: 8px;
    }
  `,
})
export class CompareDialog {
  protected readonly ref = inject<DialogRef<Picked>>(DialogRef);
  protected readonly data = inject<Compare>(DIALOG_DATA);
  protected readonly formats = inject(Formats);
}
