import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import {
  Component,
  ElementRef,
  Signal,
  computed,
  effect,
  inject,
  resource,
  signal,
} from '@angular/core';
import { Problem, faultKind, problemOf } from '@erp/api';
import { Language, TranslocoPipe } from '@erp/texts';
import {
  CheckField,
  Chips,
  Confirm,
  DateField,
  DialogFrame,
  Fault,
  Field,
  Formats,
  Icon,
  State,
  Toasts,
} from '@erp/ui';
import {
  ChangeItem,
  HistoryLine,
  Json,
  Level,
  LevelValue,
  Place,
  Range,
  SettingDetail,
  SettingsApi,
  levels,
} from '../api';
import { pause } from '../list/company-picker';
import { SettingWords, readNumber, sameValue, startOf } from '../words';
import { Typed, ValueEditor, typedKinds, valueOf } from './value-editor';

export interface SettingToOpen {
  key: string;
  place: Place;
  /** False when the address of the page moved on, for example with Back. */
  isOpen: Signal<boolean>;
  /** After each save, so the list behind it is right. */
  changed: () => void;
}

/** The API takes a reason of 3 letters or more. */
const ShortestReason = 3;
/** Until the markets have rows of their own (T245), the platform and a market follow the time of Egypt. */
const PlatformZone = 'Africa/Cairo';
/** The longest time that a browser can wait. */
const LongestWait = 2 ** 31 - 1;

interface Planned {
  id: string;
  level: Level;
  text: string;
  from: string;
  by: string | null;
  reason: string;
}

/**
 * One setting (PA-08): its value at every level, where the value in force comes from, who changed it and why, and the form
 * for this place. Nothing is saved before the person saw what it does (FR-051) and wrote a reason.
 */
@Component({
  selector: 'app-setting-drawer',
  imports: [
    CheckField,
    Chips,
    DateField,
    DialogFrame,
    Fault,
    Field,
    Icon,
    State,
    TranslocoPipe,
    ValueEditor,
  ],
  templateUrl: './detail.html',
  styleUrl: './detail.css',
  host: { class: 'is-wide' },
})
export class SettingDrawer {
  private readonly api = inject(SettingsApi);
  private readonly ref = inject(DialogRef);
  private readonly confirm = inject(Confirm);
  private readonly toasts = inject(Toasts);
  private readonly page = inject<ElementRef<HTMLElement>>(ElementRef);
  protected readonly data = inject<SettingToOpen>(DIALOG_DATA);
  protected readonly language = inject(Language);
  protected readonly formats = inject(Formats);
  protected readonly words = inject(SettingWords);

  protected readonly setting = resource({
    loader: () => this.api.find(this.data.key, this.data.place),
  });
  /** Stays on the screen while it is read again. */
  protected readonly shown = signal<SettingDetail | null>(null);
  protected readonly fault = computed(() => faultKind(this.setting.error()));
  protected readonly now = signal(Date.now());
  protected readonly zone = computed(() => this.shown()?.timeZone ?? PlatformZone);

  protected readonly own = computed<LevelValue | null>(
    () => this.shown()?.levels.find((l) => l.level === this.data.place.level) ?? null,
  );
  protected readonly canType = computed(() => {
    const setting = this.shown();
    return !!setting?.kind && setting.canChange && typedKinds.includes(setting.kind);
  });
  /** Why there is no form. */
  protected readonly why = computed(() => {
    const setting = this.shown();
    if (!setting || this.canType()) {
      return null;
    }

    const here = levels.indexOf(this.data.place.level);
    if (setting.lockedBy && levels.indexOf(setting.lockedBy) < here) {
      return {
        icon: 'lock' as const,
        text: this.words.say('locked_by', { level: this.words.level(setting.lockedBy) }),
      };
    }

    if (!setting.allowedLevels.includes(this.data.place.level)) {
      const where = setting.allowedLevels.map((l) => this.words.level(l)).join('، ');
      return { icon: 'info' as const, text: this.words.say('not_here', { levels: where }) };
    }

    return {
      icon: 'info' as const,
      text: this.words.say(setting.canChange ? 'editor_later' : 'read_only'),
    };
  });

  // What the person typed. Null is «not touched», so a new answer of the server never takes a word away.
  protected readonly typed = signal<Typed>(null);
  protected readonly isBack = signal(false);
  protected readonly lock = signal<boolean | null>(null);
  protected readonly min = signal<string | null>(null);
  protected readonly max = signal<string | null>(null);
  protected readonly rangeUnlimited = signal<boolean | null>(null);
  protected readonly rangeChoices = signal<readonly string[] | null>(null);
  protected readonly isRangeBack = signal(false);
  protected readonly day = signal('');
  protected readonly reason = signal('');
  protected readonly outside = signal<'fix' | 'keep_as_exception' | null>(null);

  protected readonly saved = computed<Json>(() => this.own()?.value ?? this.shown()?.value ?? null);
  protected readonly isLocked = computed(() => this.lock() ?? this.own()?.isLocked ?? false);
  protected readonly canLock = computed(() => {
    const here = levels.indexOf(this.data.place.level);
    return this.shown()?.allowedLevels.some((l) => levels.indexOf(l) > here) ?? false;
  });
  protected readonly isChoice = computed(() =>
    ['choice', 'multi_choice'].includes(this.shown()?.kind ?? ''),
  );
  /** Only the platform and a market narrow the range, and not where records have values of their own (T267). */
  protected readonly canNarrow = computed(() => {
    const setting = this.shown();
    return (
      this.data.place.level !== 'company' &&
      setting?.recordTypes.length === 0 &&
      ['limit', 'number', 'amount', 'choice', 'multi_choice'].includes(setting.kind ?? '')
    );
  });
  protected readonly allChoices = computed(() =>
    (this.shown()?.shape?.choices ?? []).map((c) => ({
      value: c.value,
      name: this.words.pick(c.name) || c.value,
    })),
  );
  protected readonly allowedChoices = computed(
    () =>
      this.rangeChoices() ?? this.shown()?.range.choices ?? this.allChoices().map((c) => c.value),
  );
  protected readonly rangeText = computed(() => {
    const setting = this.shown();
    return setting ? this.words.range(setting.range, setting.shape) : '';
  });

  private readonly value = computed<Json>(() =>
    valueOf(this.shown()?.kind ?? null, this.typed(), this.saved()),
  );
  /** Before the server is asked: a number that is not one, or is outside. */
  protected readonly valueError = computed(() => {
    const [setting, value] = [this.shown(), this.value()];
    if (this.typed() === null || this.isBack() || !setting) {
      return '';
    }

    if (value === null) {
      return this.words.say('write_value');
    }

    const range = this.newRange() ?? setting.range;
    return this.words.isOutside(range, value) ? this.words.range(range, setting.shape) : '';
  });
  private readonly newRange = computed<Range | null>(() => {
    const setting = this.shown();
    if (!setting) {
      return null;
    }

    if (this.isChoice()) {
      const choices = this.rangeChoices();
      return choices &&
        !sameValue(
          [...choices].sort(),
          [...(setting.range.choices ?? this.allChoices().map((c) => c.value))].sort(),
        )
        ? { allowUnlimited: false, choices }
        : null;
    }

    const { range } = setting;
    const end = (typed: string | null, saved: number | null | undefined) =>
      typed === null ? (saved ?? null) : readNumber(typed);
    const next = {
      min: end(this.min(), range.min),
      max: end(this.max(), range.max),
      allowUnlimited: this.rangeUnlimited() ?? range.allowUnlimited,
    };
    return next.min === (range.min ?? null) &&
      next.max === (range.max ?? null) &&
      next.allowUnlimited === range.allowUnlimited
      ? null
      : next;
  });
  protected readonly rangeError = computed(() => {
    const wrong = [this.min(), this.max()].some((t) => t?.trim() && readNumber(t) === null);
    const range = this.newRange();
    return wrong
      ? this.words.say('write_number')
      : typeof range?.min === 'number' && typeof range.max === 'number' && range.min > range.max
        ? this.words.say('min_over_max')
        : range?.choices?.length === 0
          ? this.words.say('one_choice')
          : '';
  });

  private readonly items = computed<readonly ChangeItem[]>(() => {
    const [setting, own] = [this.shown(), this.own()];
    if (!setting || !this.canType() || this.valueError() || this.rangeError()) {
      return [];
    }

    const { level, scope } = this.data.place;
    const at = { key: setting.key, level, scopeId: scope || undefined };
    const items: ChangeItem[] = [];
    const isNew = this.typed() !== null && !sameValue(this.value(), own?.value ?? null);
    const value = isNew ? { value: this.value() } : {};
    if (this.isBack()) {
      items.push({ op: 'inherit', ...at });
    } else if (this.isLocked() !== (own?.isLocked ?? false)) {
      items.push({ op: this.isLocked() ? 'lock' : 'unlock', ...at, ...value });
    } else if (isNew) {
      items.push({ op: 'set_value', ...at, ...value });
    }

    const range = this.newRange();
    if (this.isRangeBack()) {
      items.push({ op: 'set_policy', ...at, policy: { range: null } });
    } else if (range) {
      const { min, max, allowUnlimited, choices } = range;
      items.push({
        op: 'set_policy',
        ...at,
        policy: { range: { min, max, allowUnlimited, choices } },
      });
    }

    return items;
  });
  protected readonly isChanged = computed(() => this.items().length > 0);
  protected readonly today = computed(() => this.formats.today(this.zone()));
  private readonly from = computed(() =>
    this.day() && this.day() !== this.today() ? startOf(this.day(), this.zone()) : null,
  );

  protected readonly preview = resource({
    params: () => (this.isChanged() ? { items: this.items(), from: this.from() } : undefined),
    loader: async ({ params, abortSignal }) => {
      await pause(300, abortSignal);
      return this.api.preview(this.data.place, params.items, params.from);
    },
  });
  protected readonly effectOf = computed(() =>
    this.preview.hasValue() ? this.preview.value() : null,
  );
  protected readonly previewFault = computed<Problem | null>(() => {
    const error = this.preview.error();
    return error ? problemOf(error.cause ?? error) : null;
  });
  protected readonly after = computed(() => {
    const after = this.effectOf()?.differences.find((d) => d.op !== 'set_policy')?.after;
    const setting = this.shown();
    return after && setting
      ? {
          value: this.words.value(setting.kind, setting.shape, after.value),
          level: this.words.level(after.source),
        }
      : null;
  });

  protected readonly busy = signal(false);
  protected readonly saveFault = signal<Problem | null>(null);
  protected readonly hasReason = computed(() => this.reason().trim().length >= ShortestReason);
  protected readonly canSave = computed(() => {
    const effect = this.effectOf();
    return (
      !!effect?.canSave &&
      this.hasReason() &&
      !this.busy() &&
      (effect.outOfRangeCompanies.length === 0 || this.outside() !== null)
    );
  });
  /** The same press again, after a lost answer, is the same change. */
  private lastTry = { of: '', key: '' };

  protected readonly isAll = signal(false);
  protected readonly history = computed(() =>
    (this.shown()?.history ?? []).slice(0, this.isAll() ? undefined : 3),
  );
  /** By the time now: a change whose day has come is not planned any more, even when the page stayed open. */
  protected readonly planned = computed<readonly Planned[]>(() => {
    const setting = this.shown();
    if (!setting) {
      return [];
    }

    const values = setting.levels.flatMap((level) =>
      level.planned.map((p) => ({
        id: p.setBy?.id ?? '',
        level: level.level,
        text:
          p.value === null
            ? this.words.say('op.inherit')
            : this.words.value(setting.kind, setting.shape, p.value),
        from: p.from,
        by: p.setBy?.by ?? null,
        reason: p.setBy?.reason ?? '',
      })),
    );
    const ranges = setting.history
      .filter((h) => h.op === 'set_policy' && h.state === 'scheduled')
      .map((h) => ({
        id: h.setBy.id,
        level: h.level,
        text: this.words.range(h.new as unknown as Range | null, setting.shape),
        from: h.effectiveFrom,
        by: h.setBy.by,
        reason: h.setBy.reason,
      }));
    return [...values, ...ranges]
      .filter((p) => Date.parse(p.from) > this.now())
      .sort((a, b) => a.from.localeCompare(b.from));
  });

  constructor() {
    effect(() => {
      if (this.setting.hasValue()) {
        this.shown.set(this.setting.value());
        this.now.set(Date.now());
      }
    });
    effect(() => {
      if (!this.data.isOpen()) {
        this.ref.close();
      }
    });
    // On the minute that a planned change starts, the page reads the setting again.
    effect((clean) => {
      const next = this.planned()[0];
      if (next) {
        const wait = Math.min(Date.parse(next.from) - Date.now() + 1000, LongestWait);
        const timer = setTimeout(() => {
          this.now.set(Date.now());
          this.setting.reload();
        }, wait);
        clean(() => clearTimeout(timer));
      }
    });
    // Another preview may name other companies, so the choice for the old ones does not stay.
    effect(() => {
      this.effectOf();
      this.outside.set(null);
    });
    // A refusal stays until the person types again. A new answer of the server alone does not take it away.
    effect(() => {
      this.typed();
      this.isBack();
      this.lock();
      this.min();
      this.max();
      this.rangeUnlimited();
      this.rangeChoices();
      this.isRangeBack();
      this.day();
      this.saveFault.set(null);
    });
  }

  protected retry(): void {
    this.setting.reload();
  }

  protected goBack(isBack: boolean): void {
    this.isBack.set(isBack);
    this.typed.set(null);
    this.lock.set(null);
  }

  protected goRangeBack(isBack: boolean): void {
    this.isRangeBack.set(isBack);
    this.min.set(null);
    this.max.set(null);
    this.rangeUnlimited.set(null);
    this.rangeChoices.set(null);
  }

  protected scopeOf(level: LevelValue): string {
    if (level.level === 'market' && level.scopeId) {
      return this.words.market(level.scopeId, level.scopeName);
    }

    return level.scopeName ? this.language.pick(level.scopeName) : (level.scopeId ?? '');
  }

  protected show(value: Json): string {
    const setting = this.shown();
    return setting ? this.words.value(setting.kind, setting.shape, value) : '';
  }

  /** Both sides of a line of the history, in words. */
  protected sides(line: HistoryLine): { old: string; new: string } {
    if (line.op === 'set_policy') {
      const shape = this.shown()?.shape ?? null;
      const say = (value: Json) => this.words.range(value as unknown as Range | null, shape);
      return { old: say(line.old), new: say(line.new) };
    }

    return {
      old: this.show(line.old),
      new: line.op === 'inherit' ? this.words.say('op.inherit') : this.show(line.new),
    };
  }

  protected isWaiting(line: HistoryLine): boolean {
    return line.state === 'scheduled' && Date.parse(line.effectiveFrom) > this.now();
  }

  protected canCancel(change: Planned): boolean {
    return change.level === this.data.place.level && change.id !== '' && !!this.shown()?.canChange;
  }

  protected async cancel(change: Planned): Promise<void> {
    const isDone = await this.confirm.ask({
      title: this.words.say('cancel.title'),
      text: this.words.say('cancel.text', {
        value: change.text,
        date: this.formats.time(change.from, this.zone()),
      }),
      undo: { isPossible: true, text: this.words.say('cancel.undo') },
      reason: {},
      yes: this.words.say('cancel.yes'),
      no: this.words.say('cancel.no'),
      run: (reason) =>
        this.api.cancel(change.id, this.data.place, this.data.place.level === 'company', reason),
    });
    if (isDone) {
      this.toasts.show({ kind: 'ok', text: this.words.say('cancel.done') });
      this.refresh();
    }
  }

  protected async save(): Promise<void> {
    const effect = this.effectOf();
    if (!effect || !this.canSave()) {
      return;
    }

    const attempt = JSON.stringify([effect.previewToken, this.reason(), this.outside()]);
    if (this.lastTry.of !== attempt) {
      this.lastTry = { of: attempt, key: crypto.randomUUID() };
    }

    this.busy.set(true);
    this.saveFault.set(null);
    try {
      const done = await this.api.save(
        effect.previewToken,
        this.reason().trim(),
        this.outside(),
        this.lastTry.key,
      );
      const isLater = done.state === 'scheduled';
      this.toasts.show({
        kind: 'ok',
        text: isLater
          ? this.words.say('saved_later', {
              date: this.formats.time(done.effectiveFrom, this.zone()),
            })
          : this.words.say('saved'),
      });
      this.clear();
      this.refresh();
      this.page.nativeElement.querySelector('.dialog-body')?.scrollTo({ top: 0 });
    } catch (error) {
      const problem = problemOf(error);
      this.saveFault.set(problem);
      // Another person was first. Their value is shown now, and what is typed here stays.
      if (problem.code === 'stale_preview') {
        this.refresh();
        this.preview.reload();
      }
    } finally {
      this.busy.set(false);
    }
  }

  /** The words of the server about this setting, such as what is allowed. */
  protected detailOf(problem: Problem | null): string {
    return problem?.fields?.[this.data.key] ?? '';
  }

  protected close(): void {
    this.ref.close();
  }

  private clear(): void {
    this.goBack(false);
    this.goRangeBack(false);
    this.day.set('');
    this.reason.set('');
  }

  private refresh(): void {
    this.setting.reload();
    this.data.changed();
  }
}
