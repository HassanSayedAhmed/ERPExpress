import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Text2 } from '@erp/texts';
import { firstValueFrom } from 'rxjs';

/** The parts of settings-api.yaml that these screens use. */
export type Level =
  | 'default'
  | 'platform'
  | 'market'
  | 'business_type'
  | 'profile'
  | 'company'
  | 'legal_entity'
  | 'branch'
  | 'record';
export type Kind =
  | 'switch'
  | 'limit'
  | 'number'
  | 'amount'
  | 'choice'
  | 'multi_choice'
  | 'list'
  | 'text'
  | 'schedule'
  | 'object'
  | 'definition';
export type Owner = 'admin' | 'admin_implementer' | 'admin_account';
export type Json =
  string | number | boolean | null | readonly Json[] | { readonly [key: string]: Json };

/** The levels of order, from general to specific. */
export const levels: readonly Level[] = [
  'default',
  'platform',
  'market',
  'business_type',
  'profile',
  'company',
  'legal_entity',
  'branch',
  'record',
];

export interface Shape {
  unit: string | null;
  choices: readonly { value: string; name: Text2 }[];
}

export interface SettingRow {
  key: string;
  catalogueId: string | null;
  name: Text2;
  effect: Text2;
  group: string;
  fixed: boolean;
  kind: Kind | null;
  shape: Shape | null;
  value: Json;
  source: Level | null;
  lockedBy: Level | null;
  changeableBy: Owner | null;
  canChange: boolean;
  nextChange: string | null;
  lastChange: { at: string; by: string | null } | null;
}

export interface SettingRows {
  items: readonly SettingRow[];
  groups: readonly { group: string; name: Text2; count: number }[];
  nextCursor: string | null;
}

export interface SetBy {
  id: string;
  at: string;
  by: string | null;
  reason: string;
}

export interface LevelValue {
  level: Level;
  scopeId: string | null;
  scopeName: Text2 | null;
  value: Json;
  isLocked: boolean;
  isRangeException: boolean;
  inForce: boolean;
  setBy: SetBy | null;
  planned: readonly { value: Json; from: string; setBy: SetBy | null }[];
}

export type Op =
  'set_value' | 'inherit' | 'lock' | 'unlock' | 'set_policy' | 'option_on' | 'option_off';

export interface HistoryLine {
  op: Op;
  level: Level;
  scopeId: string | null;
  scopeName: Text2 | null;
  old: Json;
  new: Json;
  effectiveFrom: string;
  state: 'pending_approval' | 'scheduled' | 'applied' | 'rejected' | 'cancelled' | 'failed';
  setBy: SetBy;
}

export interface Range {
  min?: number | null;
  max?: number | null;
  step?: number | null;
  allowUnlimited: boolean;
  choices?: readonly string[] | null;
}

export interface SettingDetail extends SettingRow {
  example: Text2;
  range: Range;
  /** Only what this place itself set. */
  ownRange: Range | null;
  allowedLevels: readonly Level[];
  recordTypes: readonly string[];
  levels: readonly LevelValue[];
  history: readonly HistoryLine[];
  options: readonly { id: string; name: Text2; status: 'on' | 'off' | 'archived' }[];
  timeZone: string | null;
}

export interface Company {
  tenantId: string;
  code: string;
  name: Text2;
  market: string;
}

export interface Places {
  markets: readonly { code: string; name: Text2 | null }[];
  companies: readonly Company[];
}

/** Where a setting is looked at. `scope` is the code of the market or the number of the company. */
export interface Place {
  level: 'platform' | 'market' | 'company';
  scope: string;
}

export interface ChangeItem {
  op: Op;
  key: string;
  level: Level;
  scopeId?: string;
  value?: Json;
  policy?: { range: Pick<Range, 'min' | 'max' | 'allowUnlimited' | 'choices'> | null };
}

export interface Preview {
  previewToken: string;
  canSave: boolean;
  companies: number;
  ordersInProgress: number;
  users: number;
  stops: readonly { kind: string; name: Text2; count: number }[];
  differences: readonly {
    op: Op;
    after: { value: Json; source: Level } | null;
  }[];
  brokenRules: readonly { rule: string; message: Text2; howToFix: Text2 }[];
  outOfRangeCompanies: readonly {
    tenantId: string;
    name: Text2;
    value: Json;
    nearest: Json;
  }[];
}

export interface Saved {
  id: string;
  state: 'applied' | 'scheduled' | 'cancelled';
  effectiveFrom: string;
}

@Injectable({ providedIn: 'root' })
export class SettingsApi {
  private readonly http = inject(HttpClient);

  list(
    place: Place,
    search: { q: string; group: string; own: boolean },
    cursor?: string,
  ): Promise<SettingRows> {
    return this.get('/api/admin/settings', {
      level: place.level,
      scopeId: place.scope,
      q: search.q,
      group: search.group,
      ownValuesOnly: search.own ? 'true' : '',
      cursor,
    });
  }

  find(key: string, place: Place): Promise<SettingDetail> {
    return this.get(`/api/admin/settings/${encodeURIComponent(key)}`, {
      tenantId: place.level === 'company' ? place.scope : '',
      market: place.level === 'market' ? place.scope : '',
    });
  }

  places(q: string): Promise<Places> {
    return this.get('/api/admin/setting-places', { q });
  }

  preview(
    place: Place,
    items: readonly ChangeItem[],
    effectiveFrom: string | null,
  ): Promise<Preview> {
    const tenantIds = place.level === 'company' ? [place.scope] : [];
    return this.post('/api/admin/setting-changes/preview', { items, tenantIds, effectiveFrom });
  }

  /** The key makes a second press, or a lost answer, one change and not two. */
  save(
    previewToken: string,
    reason: string,
    outOfRange: 'fix' | 'keep_as_exception' | null = null,
    key: string = crypto.randomUUID(),
  ): Promise<Saved> {
    return this.post(
      '/api/admin/setting-changes',
      { previewToken, reason, outOfRange },
      { 'Idempotency-Key': key },
    );
  }

  cancel(id: string, place: Place, ofCompany: boolean, reason: string): Promise<Saved> {
    const query = ofCompany ? `?tenantId=${encodeURIComponent(place.scope)}` : '';
    return this.post(`/api/admin/setting-changes/${id}/cancel${query}`, { reason });
  }

  private get<T>(url: string, query: Record<string, string | undefined>): Promise<T> {
    const params = Object.fromEntries(
      Object.entries(query).filter((q): q is [string, string] => !!q[1]),
    );
    return firstValueFrom(this.http.get<T>(url, { params }));
  }

  private post<T>(url: string, body: unknown, headers: Record<string, string> = {}): Promise<T> {
    return firstValueFrom(this.http.post<T>(url, body, { headers }));
  }
}
