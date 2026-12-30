import {
  Component,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
  resource,
  signal,
  untracked,
} from '@angular/core';
import { Router } from '@angular/router';
import { Problem, faultKind, problemOf } from '@erp/api';
import { Language, TranslocoPipe } from '@erp/texts';
import { CheckField, Chips, Dialogs, Fault, Formats, Icon, PageHead, State } from '@erp/ui';
import { Company, Owner, Place, SettingRow, SettingRows, SettingsApi } from '../api';
import { SettingDrawer, SettingToOpen } from '../detail/detail';
import { SettingWords } from '../words';
import { CompanyPicker, pause } from './company-picker';

const levels = ['platform', 'market', 'company'] as const;
const ownerIcon = { admin: 'lock', admin_account: 'people', admin_implementer: 'shield' } as const;

/**
 * «الاختيارات والحدود» (PA-07): every setting with its value at one place and where it comes from. What is chosen is in the
 * address, so a link opens the same page, and Back works.
 */
@Component({
  selector: 'app-setting-list',
  imports: [CheckField, Chips, CompanyPicker, Fault, Icon, PageHead, State, TranslocoPipe],
  templateUrl: './list.html',
  styleUrl: './list.css',
})
export class SettingList {
  private readonly api = inject(SettingsApi);
  private readonly router = inject(Router);
  private readonly dialogs = inject(Dialogs);
  protected readonly language = inject(Language);
  protected readonly formats = inject(Formats);
  protected readonly words = inject(SettingWords);

  /** From the address. */
  readonly level = input<string>();
  readonly scope = input<string>();
  readonly group = input<string>();
  readonly q = input<string>();
  readonly own = input<string>();
  /** The setting that is open in the drawer. */
  readonly key = input<string>();

  protected readonly chosen = computed(() => levels.find((l) => l === this.level()) ?? 'platform');
  protected readonly levelChoices = computed(() =>
    levels.map((l) => ({ value: l, name: this.words.level(l) })),
  );
  private readonly places = resource({ loader: () => this.api.places('') });
  protected readonly markets = computed(() =>
    (this.places.hasValue() ? this.places.value().markets : []).map((m) => ({
      value: m.code,
      name: this.words.market(m.code, m.name),
    })),
  );
  /** Null while the company or the market is not chosen yet. */
  protected readonly place = computed<Place | null>(
    () => {
      const level = this.chosen();
      const scope = this.scope() ?? (level === 'market' ? this.markets()[0]?.value : undefined);
      return level === 'platform' ? { level, scope: '' } : scope ? { level, scope } : null;
    },
    { equal: (a, b) => a?.level === b?.level && a?.scope === b?.scope },
  );

  protected readonly typed = linkedSignal(() => this.q() ?? '');
  protected readonly rows = resource({
    params: () => {
      const place = this.place();
      return place
        ? { place, q: this.typed().trim(), group: this.group() ?? '', own: this.own() === '1' }
        : undefined;
    },
    loader: async ({ params, abortSignal }) => {
      await pause(params.q ? 250 : 0, abortSignal);
      return this.api.list(params.place, params);
    },
  });
  /** What is on the screen stays while the next answer is on its way, so the page does not jump. */
  protected readonly shown = linkedSignal<SettingRows | undefined, SettingRows | undefined>({
    source: () => (this.rows.hasValue() ? this.rows.value() : undefined),
    computation: (now, before) => now ?? (this.rows.error() ? undefined : before?.value),
  });
  protected readonly items = computed(() => (this.shown()?.items ?? []).filter((r) => !r.fixed));
  protected readonly fixed = computed(() => (this.shown()?.items ?? []).filter((r) => r.fixed));
  protected readonly total = computed(
    () => this.shown()?.groups.reduce((sum, g) => sum + g.count, 0) ?? 0,
  );
  protected readonly title = computed(() => {
    const group = this.shown()?.groups.find((g) => g.group === this.group());
    return group
      ? { name: this.language.pick(group.name), count: group.count }
      : { name: this.words.say('all_groups'), count: this.total() };
  });
  protected readonly fault = computed(() =>
    faultKind(this.rows.error() ?? (this.chosen() === 'market' ? this.places.error() : undefined)),
  );
  protected readonly isDenied = computed(() => {
    const error = this.rows.error();
    return error !== undefined && problemOf(error.cause ?? error).status === 403;
  });
  protected readonly more = signal<{ busy: boolean; fault: Problem | null }>({
    busy: false,
    fault: null,
  });

  /** The company by its name, once its rows are here. */
  protected readonly company = signal<Company | null>(null);

  constructor() {
    let open = '';
    effect(() => {
      const [key, place] = [this.key(), this.place()];
      if (key && place && key !== open) {
        open = key;
        void untracked(() => this.openDrawer(key, place)).then(() => (open = ''));
      }
    });
    effect(() => {
      const place = this.place();
      if (place?.level === 'company' && untracked(this.company)?.tenantId !== place.scope) {
        void this.findCompany(place.scope);
      }
    });
  }

  protected go(query: Record<string, string | null>): void {
    void this.router.navigate([], { queryParams: query, queryParamsHandling: 'merge' });
  }

  protected pickLevel(picked: readonly string[]): void {
    this.go({ level: picked[0] ?? this.chosen(), scope: null, key: null });
  }

  protected pickCompany(company: Company): void {
    this.company.set(company);
    this.go({ scope: company.tenantId });
  }

  protected search(text: string): void {
    this.typed.set(text);
    // A search looks in every group. The group that was open would hide what it finds.
    void this.router.navigate([], {
      queryParams: { q: text.trim() || null, group: null },
      queryParamsHandling: 'merge',
      replaceUrl: true,
    });
  }

  protected retry(): void {
    if (this.places.error()) {
      this.places.reload();
    }

    this.rows.reload();
  }

  protected async loadMore(): Promise<void> {
    const [shown, place] = [this.shown(), this.place()];
    if (!shown?.nextCursor || !place || this.more().busy) {
      return;
    }

    this.more.set({ busy: true, fault: null });
    try {
      const next = await this.api.list(
        place,
        { q: this.typed().trim(), group: this.group() ?? '', own: this.own() === '1' },
        shown.nextCursor,
      );
      // Another search may have come meanwhile. Its answer is not this one's.
      if (this.shown() === shown) {
        this.shown.set({ ...next, items: [...shown.items, ...next.items] });
      }

      this.more.set({ busy: false, fault: null });
    } catch (error) {
      this.more.set({ busy: false, fault: problemOf(error) });
    }
  }

  protected valueOf(row: SettingRow): string {
    return this.words.value(row.kind, row.shape, row.value);
  }

  protected ownerIcon(owner: Owner | null) {
    return ownerIcon[owner ?? 'admin'];
  }

  /** «17 إعداد» and «5 إعدادات». */
  protected count(count: number): string {
    const few = this.language.current() === 'ar' ? count > 2 && count < 11 : count === 1;
    return this.words.say(few ? 'count_few' : 'count', { count });
  }

  private async openDrawer(key: string, place: Place): Promise<void> {
    await this.dialogs.open<undefined, SettingToOpen>(
      SettingDrawer,
      {
        key,
        place,
        isOpen: computed(() => this.key() === key),
        changed: () => this.rows.reload(),
      },
      { asDrawer: true },
    );
    // Back closes the drawer too, and then the address has moved already.
    if (this.key() === key) {
      this.go({ key: null });
    }
  }

  private async findCompany(tenantId: string): Promise<void> {
    // The name is a help. Without it the page still works, so a fault here says nothing.
    const detail = await this.api.places(tenantId).catch(() => null);
    const found = detail?.companies.find((c) => c.tenantId === tenantId);
    if (found && this.place()?.scope === tenantId) {
      this.company.set(found);
    }
  }
}
