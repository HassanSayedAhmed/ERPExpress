import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import {
  Component,
  ElementRef,
  Injectable,
  computed,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { Problem, problemOf } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { DialogFrame, Dialogs } from '../dialog';
import { Choice, SelectField } from '../fields';
import { Formats } from '../formats';
import { Icon } from '../icon';
import { Fault } from '../sign-in/fault';

/** The choice «تانية». It says nothing alone, so the details are needed with it. */
export const OtherReason = 'other';

/** The API takes a reason of 3 letters or more. */
const ShortestReason = 3;

export interface Confirmation {
  /** The question itself, such as «تكشف بيانات العميل؟». */
  title: string;
  /** What will happen, in one or two sentences. */
  text: string;
  /** What is different after it, when it is more than one thing. Without `from`, only the new state. */
  changes?: readonly { name: string; from?: string; to: string }[];
  /** What it costs, and the balance before and after. The label of `yes` repeats the amount. */
  amounts?: readonly {
    name: string;
    money: { amount: string; currency: string };
    isTotal?: boolean;
  }[];
  /** Always said: until when and how it can be undone, or what it means that it cannot (FR-045). */
  undo: { isPossible: boolean; text: string };
  /** Asks why, for the log. With choices, the details are only needed for `OtherReason`. */
  reason?: { choices?: readonly Choice[] };
  /** A verb and its object, such as «اكشف البيانات وادفع 15 ج.م». */
  yes: string;
  /** The safe way, in its own words, such as «لأ، استنى رد العميل». */
  no: string;
  /** For a delete, a stop or a close. */
  isDanger?: boolean;
  /** The work. The dialog waits for it, and stays open with the words of the server when it is refused. */
  run: (reason: string) => Promise<unknown>;
}

/**
 * The one question before something that costs money or cannot be undone (FR-045). Nothing else asks: a delete that can
 * come back uses a toast with «تراجع».
 */
@Injectable({ providedIn: 'root' })
export class Confirm {
  private readonly dialogs = inject(Dialogs);

  /** True when the work was done. */
  async ask(confirmation: Confirmation): Promise<boolean> {
    const isDone = await this.dialogs.open<boolean, Confirmation>(ConfirmDialog, confirmation, {
      focus: '[data-safe]',
    });
    return isDone === true;
  }
}

@Component({
  selector: 'erp-confirm',
  imports: [DialogFrame, Fault, Icon, SelectField, TranslocoPipe],
  template: `
    <erp-dialog [title]="data.title" [isBusy]="busy()">
      <p class="muted">{{ data.text }}</p>
      @if (data.changes; as changes) {
        <section>
          <h3 class="t-ui">{{ 'confirm.changes' | transloco }}</h3>
          <dl>
            @for (change of changes; track change.name) {
              <div>
                <dt class="muted">{{ change.name }}</dt>
                <dd>
                  @if (change.from) {
                    <span class="sr">{{ 'confirm.was' | transloco }}</span>
                    <bdi
                      ><s class="muted">{{ change.from }}</s></bdi
                    >
                    <erp-icon name="next" class="small flip" />
                    <span class="sr">{{ 'confirm.becomes' | transloco }}</span>
                  }
                  <bdi
                    ><b>{{ change.to }}</b></bdi
                  >
                </dd>
              </div>
            }
          </dl>
        </section>
      }
      @if (data.amounts; as amounts) {
        <dl class="ledger">
          @for (amount of amounts; track amount.name) {
            <div [class.total]="amount.isTotal">
              <dt>{{ amount.name }}</dt>
              <dd class="num">
                <bdi>{{ formats.money(amount.money) }}</bdi>
              </dd>
            </div>
          }
        </dl>
      }
      @if (data.reason; as reason) {
        <form id="confirm-reason" (submit)="$event.preventDefault()">
          @if (reason.choices; as choices) {
            <erp-select
              [label]="'confirm.reason' | transloco"
              [placeholder]="'confirm.pick' | transloco"
              [choices]="choices"
              [error]="wrong() === 'choice' ? ('confirm.pick_one' | transloco) : ''"
              [disabled]="busy()"
              [(value)]="choice"
            />
          }
          <div class="field" [class.is-error]="wrong() === 'details'">
            <label class="field-label" for="confirm-details">{{
              (reason.choices ? 'confirm.details' : 'confirm.reason') | transloco
            }}</label>
            <textarea
              #details
              class="input"
              id="confirm-details"
              rows="3"
              maxlength="500"
              [readOnly]="busy()"
              [attr.aria-required]="needsDetails()"
              [attr.aria-invalid]="wrong() === 'details' ? true : null"
              aria-describedby="confirm-details-msg"
              (input)="typed.set(details.value)"
            ></textarea>
            <div class="field-msg" id="confirm-details-msg" [attr.role]="wrong() ? 'alert' : null">
              @if (wrong() === 'details') {
                <erp-icon name="warning" class="small" /><span>{{
                  'confirm.write_it' | transloco
                }}</span>
              } @else {
                {{ 'confirm.logged' | transloco }}
              }
            </div>
          </div>
        </form>
      }
      <p class="undo" [class.final]="!data.undo.isPossible">
        <erp-icon [name]="data.undo.isPossible ? 'info' : 'warning'" class="small" />
        <span>{{ data.undo.text }}</span>
      </p>
      <erp-fault [problem]="fault()" />
      <div dialogActions class="buttons">
        <button
          type="button"
          class="btn btn-lg"
          [class.btn-danger]="data.isDanger"
          [class.btn-primary]="!data.isDanger"
          [class.is-loading]="busy()"
          [attr.aria-busy]="busy()"
          (click)="go()"
        >
          {{ data.yes }}
        </button>
        <button
          type="button"
          class="btn btn-ghost"
          data-safe
          [disabled]="busy()"
          (click)="ref.close(false)"
        >
          {{ data.no }}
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
    section,
    dl,
    form,
    .buttons {
      display: grid;
      gap: 8px;
    }
    .buttons {
      flex: 1;
    }
    dl > div {
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      gap: 4px 12px;
    }
    dd erp-icon {
      margin-inline: 4px;
      vertical-align: middle;
    }
    .ledger {
      gap: 4px;
      padding: 12px 16px;
      border-radius: var(--radius-md);
      background: var(--surface);
      font-size: 15px;
    }
    .ledger .total {
      padding-block-start: 8px;
      border-block-start: 1px solid var(--line);
      font-weight: 700;
    }
    .undo {
      display: flex;
      gap: 8px;
      color: var(--ink-2);
      font: 400 14px/22px var(--font-ui);
    }
    .undo erp-icon {
      margin-block-start: 3px;
    }
    .undo.final {
      color: var(--danger);
    }
  `,
})
export class ConfirmDialog {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly details = viewChild<ElementRef<HTMLTextAreaElement>>('details');
  protected readonly ref = inject<DialogRef<boolean>>(DialogRef);
  protected readonly data = inject<Confirmation>(DIALOG_DATA);
  protected readonly formats = inject(Formats);

  protected readonly choice = signal('');
  protected readonly typed = signal('');
  protected readonly busy = signal(false);
  protected readonly fault = signal<Problem | null>(null);
  /** The person pressed the button once, so the missing part is shown until it is there. */
  private readonly isTried = signal(false);

  protected readonly needsDetails = computed(
    () => !this.data.reason?.choices || this.choice() === OtherReason,
  );
  private readonly missing = computed<'choice' | 'details' | null>(() => {
    if (!this.data.reason) {
      return null;
    }

    if (this.data.reason.choices && !this.choice()) {
      return 'choice';
    }

    return this.needsDetails() && this.typed().trim().length < ShortestReason ? 'details' : null;
  });
  protected readonly wrong = computed(() => (this.isTried() ? this.missing() : null));

  protected async go(): Promise<void> {
    if (this.busy()) {
      return;
    }

    this.isTried.set(true);
    const missing = this.missing();
    if (missing) {
      const field = missing === 'choice' ? null : this.details()?.nativeElement;
      (field ?? this.host.nativeElement.querySelector('select'))?.focus();
      return;
    }

    this.busy.set(true);
    this.fault.set(null);
    try {
      await this.data.run(this.reason());
      this.ref.close(true);
    } catch (error) {
      this.fault.set(problemOf(error));
    } finally {
      this.busy.set(false);
    }
  }

  /** The choice in its words, and the details after it. */
  private reason(): string {
    const choice = this.data.reason?.choices?.find((c) => c.value === this.choice());
    return [choice?.value === OtherReason ? '' : choice?.name, this.typed().trim()]
      .filter(Boolean)
      .join(' · ');
  }
}
