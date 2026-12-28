import { Component, computed, inject, input, output, signal } from '@angular/core';
import { Problem, problemOf } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { Compare, CompareDialog, Difference, Picked } from '../compare';
import { Dialogs } from '../dialog';
import { Formats } from '../formats';
import { Icon } from '../icon';

/**
 * The answer of the server when it said no, in its own words. More words can follow it.
 * When another person saved the same record first, it says who and when (data-model rule 6). A screen that edits a record
 * gives `compare`, so the person sees both and picks one. Nothing is saved over the other person without that.
 */
@Component({
  selector: 'erp-fault',
  imports: [Icon, TranslocoPipe],
  template: `
    @if (problem(); as fault) {
      <div class="banner err" role="alert">
        <erp-icon name="warning" />
        <span>
          @if (first(); as saved) {
            {{ 'saved_first.' + (saved.by ? 'by' : 'by_someone') | transloco: saved }}
            {{ 'saved_first.not_yet' | transloco }}
          } @else {
            {{
              fault.title ||
                ('state.' + (fault.code === 'offline' ? 'offline' : 'error') + '_text' | transloco)
            }}
          }
          <ng-content />
          @if (first() && compare()) {
            <button
              type="button"
              class="btn btn-secondary btn-sm"
              [class.is-loading]="busy()"
              [attr.aria-busy]="busy()"
              (click)="show()"
            >
              {{ 'saved_first.show' | transloco }}
            </button>
            @if (unread(); as other) {
              <span class="unread">{{ other.title || (own(other) | transloco) }}</span>
            }
          }
        </span>
      </div>
    }
  `,
  // No box of its own, so that an empty one leaves no gap in the page.
  styles: `
    :host {
      display: contents;
    }
    button {
      margin-inline-start: 4px;
    }
    .unread {
      display: block;
    }
  `,
})
export class Fault {
  private readonly dialogs = inject(Dialogs);
  private readonly formats = inject(Formats);
  readonly problem = input.required<Problem | null>();
  /**
   * Reads the record again and gives what is saved now beside what the person typed. Keep the new version of that
   * answer: the next save sends it, so a third person who saves meanwhile is not lost either.
   */
  readonly compare = input<() => Promise<readonly Difference[]>>();
  /** `yours`: save again with the new version. `saved`: put the saved values in the fields. */
  readonly picked = output<Picked>();

  protected readonly busy = signal(false);
  protected readonly unread = signal<Problem | null>(null);
  protected readonly first = computed(() => {
    const problem = this.problem();
    return problem?.code === 'changed_by_other' && problem.changedAt
      ? // The marks keep a name in the other direction in its place.
        {
          by: problem.changedBy ? `\u2068${problem.changedBy}\u2069` : '',
          ago: this.formats.ago(problem.changedAt),
          at: problem.changedAt,
        }
      : null;
  });

  protected own(problem: Problem): string {
    return `state.${problem.code === 'offline' ? 'offline' : 'error'}_text`;
  }

  protected async show(): Promise<void> {
    const [compare, first] = [this.compare(), this.first()];
    if (!compare || !first || this.busy()) {
      return;
    }

    this.busy.set(true);
    this.unread.set(null);
    let differences: readonly Difference[];
    try {
      differences = await compare();
    } catch (error) {
      this.unread.set(problemOf(error));
      return;
    } finally {
      this.busy.set(false);
    }

    const picked = await this.dialogs.open<Picked, Compare>(CompareDialog, {
      by: first.by,
      at: first.at,
      differences: differences.filter((d) => d.saved !== d.yours),
    });
    if (picked) {
      this.picked.emit(picked);
    }
  }
}
