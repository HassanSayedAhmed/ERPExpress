import { Injectable, signal } from '@angular/core';

/** The settings that the screens use. In stage 2 it reads them again when the version changes (010 C-08). */
@Injectable({ providedIn: 'root' })
export class ConfigVersion {
  private readonly value = signal('0');

  /** The version of the last answer of the server. */
  readonly current = this.value.asReadonly();

  seen(version: string): void {
    this.value.set(version);
  }
}
