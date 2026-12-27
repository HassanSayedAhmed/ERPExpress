import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { components } from './foundation';

export type CompanyAccess = components['schemas']['CompanyAccess'];
export type NextStep = components['schemas']['SignInAnswer']['next'];

/** The company of the page. The address of the page decides it, so two tabs can show two companies. */
@Injectable({ providedIn: 'root' })
export class CurrentCompany {
  readonly code = signal<string | null>(null);
  /** Every time on the screens is in the zone of the company, not of the computer. */
  readonly timeZone = signal('Africa/Cairo');
}

/** The session is a cookie that no script can read. This class only asks the server. */
@Injectable({ providedIn: 'root' })
export class Session {
  private readonly http = inject(HttpClient);
  private companies: Promise<CompanyAccess[]> | null = null;

  async signIn(login: string, password: string): Promise<NextStep> {
    this.companies = null;
    return (
      await firstValueFrom(
        this.http.post<{ next: NextStep }>('/api/auth/sign-in', { login, password }),
      )
    ).next;
  }

  async sendCode(code: string): Promise<void> {
    await firstValueFrom(this.http.post('/api/auth/second-factor', { code }));
    this.companies = null;
  }

  setUpSecondFactor(): Promise<{ secret: string; uri: string }> {
    return firstValueFrom(
      this.http.post<{ secret: string; uri: string }>('/api/auth/second-factor/setup', {}),
    );
  }

  async acceptInvitation(code: string, password: string): Promise<void> {
    await firstValueFrom(
      this.http.post(`/api/invitations/${encodeURIComponent(code)}/accept`, { password }),
    );
  }

  /** The answer is the same whether the account exists or not. */
  async forgotPassword(login: string): Promise<void> {
    await firstValueFrom(this.http.post('/api/auth/forgot-password', { login }));
  }

  /** Ends every session of the person, also the one of this browser. */
  async resetPassword(login: string, code: string, password: string): Promise<void> {
    await firstValueFrom(this.http.post('/api/auth/reset-password', { login, code, password }));
    this.companies = null;
  }

  async signOut(): Promise<void> {
    this.companies = null;
    await firstValueFrom(this.http.post('/api/auth/sign-out', {}));
  }

  /** The companies that this person may enter. Asked once for each load of the page. */
  myCompanies(): Promise<CompanyAccess[]> {
    this.companies ??= firstValueFrom(this.http.get<CompanyAccess[]>('/api/me/companies')).catch(
      (error: unknown) => {
        this.companies = null;
        throw error;
      },
    );
    return this.companies;
  }
}
