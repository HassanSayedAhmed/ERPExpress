import { HttpClient } from '@angular/common/http';
import { Injectable, Signal, computed, effect, inject, signal, untracked } from '@angular/core';
import type { HubConnection } from '@microsoft/signalr';
import { firstValueFrom } from 'rxjs';
import { ConfigVersion, isNewer } from './config-version';

/** A hidden feature is not sent at all, so a screen that asks for it gets «hidden». */
export type FeatureState = 'open' | 'read_only' | 'shown_locked' | 'hidden';

export interface Words {
  ar: string;
  en: string;
}

/** An item of a list. A screen reads `fields` and never compares a name or a code (010 C-07). */
export interface SettingOption {
  id: string;
  code: string;
  name: Words;
  fields: Record<string, unknown>;
}

/** As /api/app/config gives it (settings-api.yaml, ScreenConfig). */
export interface ScreenConfig {
  configVersion: string;
  features: Record<string, FeatureState>;
  settings: Record<string, unknown>;
  lists: Record<string, SettingOption[]>;
  labels: Record<string, Words>;
}

/** A quiet screen asks after this time. With the 10 seconds of the server, a change is here within a minute (FR-056). */
const QUIET = 45_000;
const LOOK = 5_000;
/** How often the page asks a server that is behind, before it takes what that server says. A server is behind for 10 seconds at most. */
const PATIENCE = 6;

/**
 * The settings of the company of the page. Every value is a signal, so a screen changes by itself when the admin changes a
 * setting: the server says over the open connection that the version moved, and this class asks for the new settings.
 */
@Injectable({ providedIn: 'root' })
export class Settings {
  private readonly http = inject(HttpClient);
  private readonly version = inject(ConfigVersion);
  private readonly company = signal<string | null>(null);
  private readonly loaded = signal<{ company: string; config: ScreenConfig } | null>(null);
  private connection: HubConnection | null = null;
  private asking: Promise<void> | null = null;
  private timer: ReturnType<typeof setInterval> | null = null;
  private askedFor: string | null = null;
  private behind = 0;

  /** Null until the first answer. The settings of the last company never show in the next one. */
  readonly config = computed(() => {
    const loaded = this.loaded();
    return loaded !== null && loaded.company === this.company() ? loaded.config : null;
  });

  constructor() {
    effect(() => {
      // Once at once for each version. If the answer is still the old one, the timer asks again, and not this effect.
      const newer = this.newer();
      if (newer !== null && newer !== this.askedFor) {
        this.askedFor = newer;
        untracked(() => void this.ask());
      }
    });
  }

  /** The shell calls this when its company changes, and with null when it closes. */
  open(company: string | null): void {
    if (company === this.company()) {
      return;
    }

    this.company.set(company);
    this.behind = 0;
    void this.connection?.stop();
    this.connection = null;
    if (this.timer !== null) {
      clearInterval(this.timer);
      this.timer = null;
    }

    if (company !== null) {
      void this.ask();
      void this.listen(company);
      this.timer = setInterval(() => {
        // A page in the background asks when the person comes back to it.
        if (document.visibilityState !== 'visible') {
          return;
        }

        if (this.version.silence() >= QUIET) {
          void this.ask();
          void this.listen(company);
        } else if (this.newer() !== null) {
          void this.ask();
        }
      }, LOOK);
    }
  }

  feature(key: string): Signal<FeatureState> {
    return computed(() => this.config()?.features[key] ?? 'hidden');
  }

  /** The value of a setting that its manifest marks «forScreens». Undefined until the settings are here. */
  value<T>(key: string): Signal<T | undefined> {
    return computed(() => this.config()?.settings[key] as T | undefined);
  }

  /** The items of a list that are on, in order. */
  options(key: string): Signal<SettingOption[]> {
    return computed(() => this.config()?.lists[key] ?? []);
  }

  /** The word that the company chose, or null for the word of the product. */
  label(key: string): Signal<Words | null> {
    return computed(() => this.config()?.labels[key] ?? null);
  }

  /** The version that the server has and this page does not. */
  private newer(): string | null {
    const seen = this.version.current();
    const config = this.config();
    return config !== null &&
      seen?.company === this.company() &&
      isNewer(seen.version, config.configVersion)
      ? seen.version
      : null;
  }

  /** One question at a time. A version that moves while it runs is seen after it. */
  private ask(): Promise<void> {
    this.asking ??= this.read().finally(() => (this.asking = null));
    return this.asking;
  }

  private async read(): Promise<void> {
    const company = this.company();
    if (company === null) {
      return;
    }

    try {
      const config = await firstValueFrom(
        this.http.get<ScreenConfig>('/api/app/config', { headers: { 'X-Tenant': company } }),
      );
      this.version.seen(company, config.configVersion);
      this.loaded.set({ company, config });
      this.behind = this.newer() === null ? 0 : this.behind + 1;
      if (this.behind >= PATIENCE) {
        this.behind = 0;
        this.version.accept(company, config.configVersion);
      }
    } catch {
      // The screen goes on with what it has. The next answer of the server, or the timer, asks again.
    }

    if (this.company() !== company) {
      await this.read();
    }
  }

  private async listen(company: string): Promise<void> {
    if (this.connection !== null) {
      return;
    }

    // Loaded apart, so that the first page does not wait for it.
    const { HttpTransportType, HubConnectionBuilder, LogLevel } =
      await import('@microsoft/signalr');
    if (this.company() !== company || this.connection !== null) {
      return;
    }

    const connection = new HubConnectionBuilder()
      .withUrl(`/api/live/config?company=${encodeURIComponent(company)}`, {
        transport: HttpTransportType.WebSockets,
        skipNegotiation: true,
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (r) => Math.min(30_000, 1_000 * 2 ** r.previousRetryCount),
      })
      .configureLogging(LogLevel.None)
      .build();
    connection.on('config_version', (version: string) => {
      if (this.connection === connection) {
        this.version.seen(company, version);
      }
    });
    this.connection = connection;
    try {
      await connection.start();
    } catch {
      // A network that stops WebSocket. The timer asks by itself, and tries to connect again.
      if (this.connection === connection) {
        this.connection = null;
      }
    }
  }
}
