import { Injectable, signal } from '@angular/core';

/**
 * The version that the server uses now for the settings of a company. It comes with every answer and with the push (010 C-08).
 * Its three parts only grow: the platform, the company, and the last start.
 */
@Injectable({ providedIn: 'root' })
export class ConfigVersion {
  private readonly last = signal<{ company: string; version: string } | null>(null);
  private heardAt = 0;

  readonly current = this.last.asReadonly();

  /** An older one comes from a server that has not read the change yet, or from an answer that was on its way. It says nothing new. */
  seen(company: string, version: string): void {
    this.heardAt = Date.now();
    const last = this.last();
    if (last?.company !== company || isNewer(version, last.version)) {
      this.last.set({ company, version });
    }
  }

  /** The server keeps saying an older one, for example after a restore of its database. Then it is right. */
  accept(company: string, version: string): void {
    this.last.set({ company, version });
  }

  /** How long the server has said nothing, in milliseconds. */
  silence(): number {
    return Date.now() - this.heardAt;
  }
}

export function isNewer(version: string, than: string): boolean {
  const [a, b] = [parts(version), parts(than)];
  const first = a.findIndex((part, i) => part !== b[i]);
  return first >= 0 && a[first] > b[first];
}

function parts(version: string): number[] {
  const [platform, company, started] = version.split('.');
  return [Number(platform), Number(company), parseInt(started, 16)];
}
