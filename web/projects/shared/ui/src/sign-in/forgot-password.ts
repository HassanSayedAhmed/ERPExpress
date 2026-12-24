import { Component, DestroyRef, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Problem, Session, problemOf } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { Field } from '../field';
import { Icon } from '../icon';
import { AuthFrame } from './auth-frame';
import { Fault } from './fault';
import { NewPassword } from './new-password';

/** Time for the email to arrive, before the person can ask for another code. */
const Wait = 60_000;

/**
 * A new password with a code (FR-008). The server never says whether the account exists, so this page does not know it,
 * and its words must not promise that a code was sent.
 */
@Component({
  selector: 'erp-forgot-password',
  imports: [AuthFrame, Fault, Field, Icon, NewPassword, RouterLink, TranslocoPipe],
  template: `
    <erp-auth-frame [app]="app()">
      @switch (step()) {
        @case ('login') {
          <h1 class="t-h1">{{ 'forgot.title' | transloco }}</h1>
          <p class="muted">{{ 'forgot.text' | transloco }}</p>
          <erp-fault [problem]="fault()" />
          <form (submit)="ask(); $event.preventDefault()">
            <erp-field
              name="login"
              autocomplete="username"
              [ltr]="true"
              [label]="'forgot.login' | transloco"
              [help]="'forgot.no_email' | transloco"
              [(value)]="login"
            />
            <button
              class="btn btn-primary btn-lg btn-block"
              [class.is-loading]="busy()"
              [disabled]="!login().trim()"
            >
              {{ 'forgot.send' | transloco }}
            </button>
          </form>
        }
        @case ('code') {
          <h1 class="t-h1">{{ 'forgot.new_title' | transloco }}</h1>
          <p class="muted" role="status">{{ 'forgot.sent' | transloco }}</p>
          <erp-fault [problem]="fault()" />
          <form (submit)="save(chosen.value()); $event.preventDefault()">
            <erp-field
              name="code"
              inputmode="numeric"
              autocomplete="one-time-code"
              [maxlength]="6"
              [ltr]="true"
              [label]="'forgot.code' | transloco"
              [(value)]="code"
            />
            <erp-new-password #chosen [label]="'forgot.password' | transloco" [fault]="fault()" />
            <p class="t-sm muted">{{ 'forgot.other_devices' | transloco }}</p>
            <button
              class="btn btn-primary btn-lg btn-block"
              [class.is-loading]="busy()"
              [disabled]="code().trim().length !== 6 || !chosen.value()"
            >
              {{ 'forgot.save' | transloco }}
            </button>
          </form>
          <div class="again">
            <p class="t-sm muted">
              {{ 'forgot.not_arrived' | transloco }} {{ 'forgot.no_email' | transloco }}
            </p>
            @if (seconds(); as rest) {
              <p class="t-sm muted" role="timer">
                {{ 'forgot.wait' | transloco: { seconds: rest } }}
              </p>
            } @else {
              <button type="button" class="btn btn-secondary" (click)="ask()">
                {{ 'forgot.again' | transloco }}
              </button>
            }
            <button type="button" class="btn btn-ghost" (click)="change()">
              {{ 'forgot.change' | transloco }}
            </button>
          </div>
        }
        @case ('done') {
          <div class="banner ok" role="status">
            <erp-icon name="check" /><span>{{ 'forgot.done' | transloco }}</span>
          </div>
        }
      }
      <a
        class="btn btn-block"
        [class]="step() === 'done' ? 'btn-primary btn-lg' : 'btn-ghost'"
        routerLink="/sign-in"
        >{{ (step() === 'done' ? 'sign_in.enter' : 'forgot.back') | transloco }}</a
      >
    </erp-auth-frame>
  `,
  styles: `
    form,
    .again {
      display: grid;
      gap: 18px;
    }
    .again {
      gap: 8px;
    }
  `,
})
export class ForgotPassword {
  private readonly session = inject(Session);
  private clock: ReturnType<typeof setInterval> | undefined;

  readonly app = input.required<string>();

  protected readonly step = signal<'login' | 'code' | 'done'>('login');
  protected readonly login = signal('');
  protected readonly code = signal('');
  /** Before the next code can be asked for. */
  protected readonly seconds = signal(0);
  protected readonly busy = signal(false);
  protected readonly fault = signal<Problem | null>(null);

  constructor() {
    inject(DestroyRef).onDestroy(() => clearInterval(this.clock));
  }

  protected ask(): Promise<void> {
    return this.run(async () => {
      await this.session.forgotPassword(this.login().trim());
      this.code.set('');
      this.step.set('code');
      this.startWait();
    });
  }

  protected save(password: string): Promise<void> {
    return this.run(async () => {
      await this.session.resetPassword(this.login().trim(), this.code().trim(), password);
      this.step.set('done');
    });
  }

  protected change(): void {
    this.fault.set(null);
    this.step.set('login');
  }

  private startWait(): void {
    const ends = Date.now() + Wait;
    const show = () => {
      this.seconds.set(Math.max(0, Math.ceil((ends - Date.now()) / 1000)));
      if (this.seconds() === 0) {
        clearInterval(this.clock);
      }
    };
    clearInterval(this.clock);
    this.clock = setInterval(show, 1000);
    show();
  }

  private async run(work: () => Promise<void>): Promise<void> {
    if (this.busy()) {
      return;
    }

    this.busy.set(true);
    this.fault.set(null);
    try {
      await work();
    } catch (error) {
      this.fault.set(problemOf(error));
    } finally {
      this.busy.set(false);
    }
  }
}
