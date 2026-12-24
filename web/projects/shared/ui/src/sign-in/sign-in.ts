import { NgTemplateOutlet } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { NextStep, Problem, Session, problemOf } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { toDataURL } from 'qrcode';
import { Field } from '../field';
import { AuthFrame } from './auth-frame';
import { Fault } from './fault';

type Step = 'password' | 'code' | 'set_up';

/** Sign-in with a phone or an email, and the second step for a person who needs one (T-10). */
@Component({
  selector: 'erp-sign-in',
  imports: [AuthFrame, Fault, Field, NgTemplateOutlet, RouterLink, TranslocoPipe],
  templateUrl: './sign-in.html',
  styles: `
    form {
      display: grid;
      gap: 18px;
    }
    .forgot {
      display: inline-flex;
      align-items: center;
      justify-self: start;
      min-height: var(--tap-min);
      font-weight: 600;
    }
    .qr {
      justify-self: center;
      width: 200px;
      height: 200px;
    }
    .secret {
      overflow-wrap: anywhere;
      padding: 8px 12px;
      border-radius: var(--radius-sm);
      background: var(--surface);
      direction: ltr;
      text-align: center;
    }
  `,
})
export class SignIn {
  private readonly session = inject(Session);
  private readonly router = inject(Router);

  /** From the route: which app this is. */
  readonly app = input.required<string>();
  /** From the address: where the person was going. */
  readonly back = input<string>();

  protected readonly ways = ['phone', 'email'] as const;
  protected readonly step = signal<Step>('password');
  protected readonly by = signal<'phone' | 'email'>('phone');
  protected readonly login = signal('');
  protected readonly password = signal('');
  protected readonly code = signal('');
  protected readonly secret = signal<{ text: string; picture: string } | null>(null);
  protected readonly busy = signal(false);
  protected readonly fault = signal<Problem | null>(null);

  protected choose(by: 'phone' | 'email'): void {
    this.by.set(by);
    this.login.set('');
    this.fault.set(null);
  }

  protected sendPassword(): Promise<void> {
    return this.run(async () => {
      const next = await this.session.signIn(this.login(), this.password());
      this.password.set('');
      await this.go(next);
    });
  }

  protected sendCode(): Promise<void> {
    return this.run(async () => {
      await this.session.sendCode(this.code().trim());
      await this.go('done');
    });
  }

  protected startAgain(): void {
    this.step.set('password');
    this.code.set('');
    this.secret.set(null);
    this.fault.set(null);
  }

  private async go(next: NextStep): Promise<void> {
    if (next === 'second_factor') {
      this.step.set('code');
    } else if (next === 'set_second_factor') {
      const { secret, uri } = await this.session.setUpSecondFactor();
      this.secret.set({
        text: secret.replace(/(.{4})(?=.)/g, '$1 '),
        picture: await toDataURL(uri, { margin: 1, width: 400 }),
      });
      this.step.set('set_up');
    } else {
      const back = this.back();
      // Only an address inside this app.
      await this.router.navigateByUrl(back?.startsWith('/') && !back.startsWith('//') ? back : '/');
    }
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
      const problem = problemOf(error);
      this.fault.set(problem);
      // The time for the second step ended.
      if (this.step() !== 'password' && problem.code === 'not_signed_in') {
        this.step.set('password');
        this.code.set('');
      }
    } finally {
      this.busy.set(false);
    }
  }
}
