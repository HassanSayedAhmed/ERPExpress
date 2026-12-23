import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Problem, Session, problemOf } from '@erp/api';
import { TranslocoPipe, TranslocoService } from '@erp/texts';
import { Field } from '../field';
import { Icon } from '../icon';
import { AuthFrame } from './auth-frame';

/** The link of an invitation. A new person makes a password. A person who has an account types theirs. */
@Component({
  selector: 'erp-invitation',
  imports: [AuthFrame, Field, Icon, RouterLink, TranslocoPipe],
  template: `
    <erp-auth-frame [app]="app()">
      @if (done()) {
        <div class="banner ok" role="status">
          <erp-icon name="check" /><span>{{ 'invitation.done' | transloco }}</span>
        </div>
        <a class="btn btn-primary btn-lg btn-block" routerLink="/sign-in">{{
          'sign_in.enter' | transloco
        }}</a>
      } @else {
        <h1 class="t-h1">{{ 'invitation.title' | transloco }}</h1>
        <p class="muted">{{ 'invitation.text' | transloco }}</p>
        @if (fault(); as problem) {
          <div class="banner err" role="alert">
            <erp-icon name="warning" />
            <span>{{
              problem.title ||
                ('state.' + (problem.code === 'offline' ? 'offline' : 'error') + '_text'
                  | transloco)
            }}</span>
          </div>
        }
        <form (submit)="send(); $event.preventDefault()">
          <erp-field
            name="password"
            type="password"
            autocomplete="new-password"
            [ltr]="true"
            [label]="'invitation.password' | transloco"
            [error]="tooShort()"
            [(value)]="password"
          />
          <erp-field
            name="repeat"
            type="password"
            autocomplete="new-password"
            [ltr]="true"
            [label]="'invitation.repeat' | transloco"
            [error]="differs() ? ('invitation.differs' | transloco) : ''"
            [(value)]="repeat"
          />
          <button
            class="btn btn-primary btn-lg btn-block"
            [class.is-loading]="busy()"
            [disabled]="!password() || password() !== repeat()"
          >
            {{ 'invitation.save' | transloco }}
          </button>
        </form>
      }
    </erp-auth-frame>
  `,
  styles: `
    form {
      display: grid;
      gap: 18px;
    }
  `,
})
export class Invitation {
  private readonly session = inject(Session);
  private readonly texts = inject(TranslocoService);

  readonly app = input.required<string>();
  /** From the address. */
  readonly code = input.required<string>();

  protected readonly password = signal('');
  protected readonly repeat = signal('');
  protected readonly busy = signal(false);
  protected readonly done = signal(false);
  protected readonly fault = signal<Problem | null>(null);
  protected readonly differs = computed(
    () => this.repeat().length >= this.password().length && this.repeat() !== this.password(),
  );
  /** The server knows the shortest length, and says it in the fault. */
  protected readonly tooShort = computed(() => {
    const length = this.fault()?.fields?.['password']?.split(':')[1];
    return length === undefined ? '' : this.texts.translate('invitation.too_short', { length });
  });

  protected async send(): Promise<void> {
    if (this.busy()) {
      return;
    }

    this.busy.set(true);
    this.fault.set(null);
    try {
      await this.session.acceptInvitation(this.code(), this.password());
      this.done.set(true);
    } catch (error) {
      this.fault.set(problemOf(error));
    } finally {
      this.busy.set(false);
    }
  }
}
