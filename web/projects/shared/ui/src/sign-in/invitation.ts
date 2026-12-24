import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Problem, Session, problemOf } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { Icon } from '../icon';
import { AuthFrame } from './auth-frame';
import { Fault } from './fault';
import { NewPassword } from './new-password';

/** The link of an invitation. A new person makes a password. A person who has an account types theirs. */
@Component({
  selector: 'erp-invitation',
  imports: [AuthFrame, Fault, Icon, NewPassword, RouterLink, TranslocoPipe],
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
        <erp-fault [problem]="fault()" />
        <form (submit)="send(chosen.value()); $event.preventDefault()">
          <erp-new-password #chosen [label]="'invitation.password' | transloco" [fault]="fault()" />
          <button
            class="btn btn-primary btn-lg btn-block"
            [class.is-loading]="busy()"
            [disabled]="!chosen.value()"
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

  readonly app = input.required<string>();
  /** From the address. */
  readonly code = input.required<string>();

  protected readonly busy = signal(false);
  protected readonly done = signal(false);
  protected readonly fault = signal<Problem | null>(null);

  protected async send(password: string): Promise<void> {
    if (this.busy()) {
      return;
    }

    this.busy.set(true);
    this.fault.set(null);
    try {
      await this.session.acceptInvitation(this.code(), password);
      this.done.set(true);
    } catch (error) {
      this.fault.set(problemOf(error));
    } finally {
      this.busy.set(false);
    }
  }
}
