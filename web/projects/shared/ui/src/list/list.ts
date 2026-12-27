import { CdkMenu, CdkMenuItem, CdkMenuItemCheckbox, CdkMenuTrigger } from '@angular/cdk/menu';
import { DOCUMENT } from '@angular/common';
import { httpResource } from '@angular/common/http';
import {
  Component,
  DestroyRef,
  computed,
  contentChildren,
  effect,
  inject,
  input,
  linkedSignal,
  output,
  resource,
  signal,
  untracked,
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Problem, problemOf } from '@erp/api';
import { Language, TranslocoPipe, TranslocoService } from '@erp/texts';
import { Dialogs } from '../dialog';
import { Formats } from '../formats';
import { Icon } from '../icon';
import { State } from '../state';
import { CellTemplate, Row, Table, TableColumn, Tone } from '../table';
import { Toasts } from '../toast';
import { BulkResult, BulkResultData } from './bulk-result';
import { ListApi, NextCursor, SavedView, TotalCount } from './list-api';
import { FiltersData, ListFilters } from './list-filters';
import {
  Filters,
  ListQuery,
  emptyQuery,
  fromAddress,
  isOfList,
  sameQuery,
  splitFilter,
  toAddress,
  toCall,
  withFilter,
} from './list-query';
import { SaveView, SaveViewData } from './save-view';

type FaultKind = 'offline' | 'denied' | 'error';

/** How many filters have a button of their own. The rest are in «فلاتر أكتر». */
const QuickFilters = 3;
const Pause = 300;

/**
 * The one list of every screen (FR-042): filters, saved views, columns, actions on many rows, export, and the empty,
 * loading and fault states. The server says what the person may see and do; this only draws it.
 *
 * `<erp-list key="shipments" source="/api/app/shipments" [emptyTitle]="…" [emptyText]="…">` with the first steps of an
 * empty list in `<div listEmpty>`.
 */
@Component({
  selector: 'erp-list',
  imports: [
    CdkMenu,
    CdkMenuItem,
    CdkMenuItemCheckbox,
    CdkMenuTrigger,
    Icon,
    State,
    Table,
    TranslocoPipe,
  ],
  templateUrl: './list.html',
  styleUrl: './list.css',
})
export class List {
  private readonly api = inject(ListApi);
  private readonly dialogs = inject(Dialogs);
  private readonly toasts = inject(Toasts);
  private readonly texts = inject(TranslocoService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly document = inject(DOCUMENT);
  protected readonly language = inject(Language);
  protected readonly formats = inject(Formats);

  /** The key of the list on the server. */
  readonly key = input.required<string>();
  /** Where the rows come from. */
  readonly source = input.required<string>();
  /** The page of a row, as for a routerLink. */
  readonly link = input<((row: Row) => string | readonly unknown[]) | null>(null);
  /** The colours of the choices, for each column. */
  readonly tones = input<Readonly<Record<string, Readonly<Record<string, Tone>>>>>({});
  /** What this list is for, and what to do first (US4.3). */
  readonly emptyTitle = input('');
  readonly emptyText = input('');
  /** Asks the person for what an action needs, such as which courier. Null: they changed their mind. */
  readonly prepare = input<
    (action: string, ids: readonly string[]) => Promise<{ input?: unknown } | null>
  >(() => Promise.resolve({}));
  /** After an action changed records. */
  readonly changed = output();

  protected readonly cells = contentChildren(CellTemplate);
  protected readonly none: ReadonlySet<string> = new Set<string>();

  protected readonly info = resource({
    params: () => this.key(),
    loader: ({ params }) => this.api.info(params),
  });
  private readonly saved = resource({
    params: () => (this.info.hasValue() ? this.key() : undefined),
    loader: ({ params }) => this.api.views(params),
  });
  /** A list without its saved views is better than no list. */
  protected readonly views = linkedSignal<SavedView[], SavedView[]>({
    source: () => (this.saved.hasValue() ? this.saved.value() : []),
    computation: (found) => found,
  });

  protected readonly isReady = signal(false);
  protected readonly viewId = signal<string | null>(null);
  protected readonly view = computed(() => this.views().find((v) => v.id === this.viewId()));
  protected readonly query = signal<ListQuery>(emptyQuery);
  protected readonly search = signal('');
  /** The start of each page before this one. */
  protected readonly cursors = signal<readonly string[]>([]);
  protected readonly picked = signal<ReadonlySet<string>>(this.none);
  /** The names of the picked rows, also of those on another page. */
  private readonly names = new Map<string, string>();
  protected readonly running = signal<string | null>(null);
  protected readonly isExporting = signal(false);
  protected readonly dense = signal(this.recall('dense') === '1');
  private typing: ReturnType<typeof setTimeout> | undefined;

  protected readonly columns = computed<TableColumn[]>(() =>
    (this.info.hasValue() ? this.info.value().columns : []).map((c) => ({
      key: c.key,
      name: this.language.pick(c.name),
      kind: c.kind,
      canSort: c.canSort,
      choices: c.options.map((o) => ({ value: o.value, name: this.language.pick(o.name) })),
      tones: this.tones()[c.key],
    })),
  );
  private readonly atStart = computed(() =>
    this.info.hasValue()
      ? this.info
          .value()
          .columns.filter((c, i) => i === 0 || c.shownAtStart)
          .map((c) => c.key)
      : [],
  );
  protected readonly shown = computed(() => {
    const wanted = this.query().columns ?? this.atStart();
    const found = this.columns().filter((c, i) => i === 0 || wanted.includes(c.key));
    return found;
  });

  protected readonly quick = computed(() =>
    this.columns()
      .filter((c) => c.kind === 'choice')
      .slice(0, QuickFilters),
  );
  protected readonly searchIn = computed(() => {
    const names = this.info.hasValue()
      ? this.info
          .value()
          .columns.filter((c) => c.inSearch)
          .map((c) => this.language.pick(c.name))
      : [];
    return this.texts.translate('list.search_in', { names: names.join(' · ') });
  });
  protected readonly canSearch = computed(
    () => this.info.hasValue() && this.info.value().columns.some((c) => c.inSearch),
  );
  protected readonly chips = computed(() => {
    this.language.current();
    return Object.entries(this.query().filters).map(([name, values]) => ({
      name,
      text: this.describe(name, values),
    }));
  });
  protected readonly isNarrowed = computed(
    () => this.search().trim() !== '' || this.chips().length > 0,
  );
  private readonly base = computed<ListQuery>(() => {
    const view = this.view();
    return view
      ? { filters: view.filters, sort: view.sort ?? '', columns: view.columns }
      : emptyQuery;
  });
  protected readonly isChanged = computed(() => !sameQuery(this.query(), this.base()));

  protected readonly page = httpResource<Row[]>(() => {
    if (!this.isReady()) {
      return undefined;
    }

    const call = toCall(this.query(), this.search());
    const cursor = this.cursors().at(-1);
    if (cursor !== undefined) {
      call.set('cursor', cursor);
    }

    const text = call.toString();
    return text ? `${this.source()}?${text}` : this.source();
  });
  /** The rows stay on the screen, paler, while the next ones come. */
  protected readonly rows = linkedSignal<Row[] | undefined, Row[] | undefined>({
    source: () => (this.page.hasValue() ? this.page.value() : undefined),
    computation: (found, before) => found ?? before?.value,
  });
  protected readonly next = computed(() => this.page.headers()?.get(NextCursor) ?? null);
  /** The server counts for the first page only. */
  protected readonly total = linkedSignal<string | null, number>({
    source: () => this.page.headers()?.get(TotalCount) ?? null,
    computation: (count, before) => (count === null ? (before?.value ?? 0) : Number(count)),
  });
  protected readonly pages = computed(() =>
    this.info.hasValue() ? Math.ceil(this.total() / this.info.value().pageSize) : 1,
  );

  private readonly problem = computed(() => problemIn(this.info.error()));
  protected readonly fault = computed(() => kindOf(this.problem()));
  protected readonly faultText = computed(() => this.words(this.problem()));
  private readonly rowsProblem = computed(() => problemIn(this.page.error()));
  protected readonly rowsFault = computed(() => kindOf(this.rowsProblem()));
  protected readonly rowsFaultText = computed(() => this.words(this.rowsProblem()));

  constructor() {
    inject(DestroyRef).onDestroy(() => clearTimeout(this.typing));
    effect(() => this.begin());
    effect(() => {
      if (this.isReady()) {
        const address = toAddress(this.query(), this.viewId(), this.isChanged());
        untracked(() => this.write(address));
      }
    });
  }

  protected reload(): void {
    this.info.reload();
  }

  /** Any change of the question starts again at the first page. */
  protected change(part: Partial<ListQuery>): void {
    this.query.update((now) => ({ ...now, ...part }));
    this.cursors.set([]);
    if (part.filters) {
      this.picked.set(this.none);
    }
  }

  protected filter(name: string, values: readonly string[]): void {
    this.change({ filters: withFilter(this.query().filters, name, values) });
  }

  protected toggle(name: string, value: string): void {
    const now = this.query().filters[name] ?? [];
    this.filter(name, now.includes(value) ? now.filter((v) => v !== value) : [...now, value]);
  }

  protected clear(): void {
    this.find('');
    this.change({ filters: {} });
  }

  protected type(text: string): void {
    clearTimeout(this.typing);
    this.typing = setTimeout(() => this.find(text), Pause);
  }

  protected find(text: string): void {
    clearTimeout(this.typing);
    if (text !== this.search()) {
      this.search.set(text);
      this.cursors.set([]);
      this.picked.set(this.none);
    }
  }

  protected forward(): void {
    const next = this.next();
    if (next !== null) {
      this.cursors.update((now) => [...now, next]);
    }
  }

  protected back(): void {
    this.cursors.update((now) => now.slice(0, -1));
  }

  protected async moreFilters(): Promise<void> {
    const filters = await this.dialogs.open<Filters, FiltersData>(
      ListFilters,
      {
        columns: this.columns().filter((c) => c.kind !== 'record'),
        filters: this.query().filters,
        count: (next) =>
          this.api.count(this.source(), { ...this.query(), filters: next }, this.search()),
      },
      { asDrawer: true },
    );
    if (filters) {
      this.change({ filters });
    }
  }

  protected isShown(key: string): boolean {
    return this.shown().some((c) => c.key === key);
  }

  protected toggleColumn(key: string): void {
    const shown = this.shown().map((c) => c.key);
    const wanted = this.columns()
      .map((c) => c.key)
      .filter((k) => (k === key ? !shown.includes(k) : shown.includes(k)));
    const columns = wanted.join() === this.atStart().join() ? null : wanted;
    this.query.update((now) => ({ ...now, columns }));
    if (this.viewId() === null) {
      this.remember('columns', columns?.join(',') ?? '');
    }
  }

  protected setDense(dense: boolean): void {
    this.dense.set(dense);
    this.remember('dense', dense ? '1' : '');
  }

  protected pick(picked: ReadonlySet<string>): void {
    const [first] = this.columns();
    for (const row of this.rows() ?? []) {
      if (picked.has(row.id)) {
        this.names.set(row.id, this.formats.show(first.kind, row[first.key], first.choices));
      }
    }

    this.picked.set(picked);
  }

  protected async run(action: string): Promise<void> {
    if (this.running() !== null) {
      return;
    }

    const ids = [...this.picked()];
    const ready = await this.prepare()(action, ids);
    if (ready === null) {
      return;
    }

    this.running.set(action);
    try {
      const lines = await this.api.run(this.key(), action, ids, ready.input);
      const others = lines.filter((l) => l.state !== 'done');
      const done = lines.length - others.length;
      // What was refused stays picked, so the person can try it again.
      this.picked.set(new Set(others.map((l) => l.id)));
      this.page.reload();
      this.changed.emit();
      if (others.length === 0) {
        this.say('list.done', 'ok', { count: done });
      } else {
        await this.dialogs.open<never, BulkResultData>(BulkResult, {
          done,
          others: others.map((l) => ({ name: this.names.get(l.id) ?? l.id, why: l.title })),
        });
      }
    } catch (error) {
      this.sayFault(error, () => void this.run(action));
    } finally {
      this.running.set(null);
    }
  }

  protected async save(format: 'xlsx' | 'csv'): Promise<void> {
    if (this.isExporting()) {
      return;
    }

    this.isExporting.set(true);
    try {
      const { name, file } = await this.api.export(
        this.key(),
        this.query(),
        this.shown().map((c) => c.key),
        this.search(),
        format,
      );
      const link = this.document.createElement('a');
      link.href = URL.createObjectURL(file);
      link.download = name;
      link.click();
      // The browser needs the address until it starts to save the file.
      setTimeout(() => URL.revokeObjectURL(link.href), 10_000);
      this.say('list.exported', 'ok', { name });
    } catch (error) {
      this.sayFault(error, () => void this.save(format));
    } finally {
      this.isExporting.set(false);
    }
  }

  protected open(view: SavedView | null): void {
    this.viewId.set(view?.id ?? null);
    this.change(view ? this.base() : { ...emptyQuery, columns: this.ownColumns() });
  }

  protected async saveNew(): Promise<void> {
    await this.dialogs.open<boolean, SaveViewData>(SaveView, {
      title: 'list.view_save',
      name: '',
      shared: false,
      canShare: this.info.hasValue() && this.info.value().canShareViews,
      save: async (name, shared) => {
        const view = await this.api.saveView(this.key(), null, name, shared, this.query());
        this.put(view);
        this.viewId.set(view.id);
      },
    });
  }

  protected async rename(): Promise<void> {
    const view = this.view();
    if (view) {
      await this.dialogs.open<boolean, SaveViewData>(SaveView, {
        title: 'list.view_rename',
        name: view.name,
        shared: view.shared,
        canShare: this.info.hasValue() && this.info.value().canShareViews,
        // Only the name and who sees it. What the person changed in the list is another button.
        save: async (name, shared) =>
          this.put(await this.api.saveView(this.key(), view.id, name, shared, this.base())),
      });
    }
  }

  protected async saveChange(): Promise<void> {
    const view = this.view();
    if (!view) {
      return;
    }

    try {
      this.put(await this.api.saveView(this.key(), view.id, view.name, view.shared, this.query()));
      this.say('list.view_saved', 'ok');
    } catch (error) {
      this.sayFault(error, () => void this.saveChange());
    }
  }

  protected async deleteView(): Promise<void> {
    const view = this.view();
    if (!view) {
      return;
    }

    const content = this.base();
    try {
      await this.api.deleteView(this.key(), view.id);
      this.views.update((all) => all.filter((v) => v.id !== view.id));
      this.open(null);
      this.toasts.show({
        text: this.texts.translate('list.view_deleted', { name: view.name }),
        action: {
          name: this.texts.translate('list.undo'),
          run: () =>
            void this.api
              .saveView(this.key(), null, view.name, view.shared, content)
              .then((again) => {
                this.put(again);
                this.open(again);
              })
              .catch((error: unknown) => this.sayFault(error)),
        },
      });
    } catch (error) {
      this.sayFault(error, () => void this.deleteView());
    }
  }

  /** Reads the address once, when the list and its views are here. */
  private begin(): void {
    if (this.isReady() || !this.info.hasValue()) {
      return;
    }

    const address = this.route.snapshot.queryParamMap;
    const wanted = address.get('view');
    if (wanted !== null && !this.saved.hasValue() && this.saved.error() === undefined) {
      return;
    }

    const view = this.views().find((v) => v.id === wanted);
    this.viewId.set(view?.id ?? null);
    this.query.set(
      fromAddress(address) ?? (view ? this.base() : { ...emptyQuery, columns: this.ownColumns() }),
    );
    this.isReady.set(true);
  }

  private write(address: URLSearchParams): void {
    const now = this.route.snapshot.queryParamMap;
    const queryParams: Record<string, string[]> = {};
    for (const name of new Set(address.keys())) {
      queryParams[name] = address.getAll(name);
    }

    for (const name of now.keys.filter((k) => !isOfList(k))) {
      queryParams[name] = now.getAll(name);
    }

    const isSame =
      now.keys.length === Object.keys(queryParams).length &&
      now.keys.every((k) => now.getAll(k).join('\n') === queryParams[k]?.join('\n'));
    if (!isSame) {
      void this.router.navigate([], {
        relativeTo: this.route,
        queryParams,
        replaceUrl: true,
      });
    }
  }

  private put(view: SavedView): void {
    this.views.update((all) =>
      [...all.filter((v) => v.id !== view.id), view].sort((a, b) => a.name.localeCompare(b.name)),
    );
  }

  private describe(name: string, values: readonly string[]): string {
    const { column: key, how } = splitFilter(name);
    const column = this.columns().find((c) => c.key === key);
    const words = values.map((v) =>
      column?.kind === 'yes_no'
        ? this.texts.translate(v === 'true' ? 'value.yes' : 'value.no')
        : // A filter on a time is most often a day.
          this.formats.show(
            column?.kind === 'time' && v.length === 10 ? 'date' : (column?.kind ?? 'text'),
            v,
            column?.choices,
          ),
    );
    return this.texts.translate(`list.how.${how}`, {
      column: column?.name ?? key,
      value: words.join(this.language.current() === 'ar' ? '، ' : ', '),
    });
  }

  private words(problem: Problem | null): string {
    return problem?.status === 403 ? this.texts.translate('list.denied') : (problem?.title ?? '');
  }

  private say(key: string, kind: 'ok' | 'plain', values: Record<string, unknown> = {}): void {
    this.toasts.show({ text: this.texts.translate(key, values), kind });
  }

  private sayFault(error: unknown, again?: () => void): void {
    const fault = problemOf(error);
    this.toasts.show({
      kind: 'err',
      text:
        fault.title ||
        this.texts.translate(`state.${fault.code === 'offline' ? 'offline' : 'error'}_text`),
      // The server would say the same again to a question that is wrong.
      action:
        again && (fault.code === 'offline' || fault.status >= 500)
          ? { name: this.texts.translate('state.retry'), run: again }
          : undefined,
    });
  }

  private ownColumns(): readonly string[] | null {
    return this.recall('columns')?.split(',').filter(Boolean) ?? null;
  }

  /** What the person chose for this list on this computer. A browser can refuse to keep it. */
  private recall(what: string): string | null {
    try {
      return this.document.defaultView?.localStorage.getItem(this.place(what)) ?? null;
    } catch {
      return null;
    }
  }

  private remember(what: string, value: string): void {
    try {
      if (value) {
        this.document.defaultView?.localStorage.setItem(this.place(what), value);
      } else {
        this.document.defaultView?.localStorage.removeItem(this.place(what));
      }
    } catch {
      // It stays for this visit only.
    }
  }

  private place(what: string): string {
    return what === 'dense' ? 'erp.list.dense' : `erp.list.${this.key()}.${what}`;
  }
}

function problemIn(error: Error | undefined): Problem | null {
  return error === undefined
    ? null
    : problemOf(error.name === 'HttpErrorResponse' ? error : (error.cause ?? error));
}

function kindOf(problem: Problem | null): FaultKind | null {
  if (problem === null) {
    return null;
  }

  return problem.code === 'offline' ? 'offline' : problem.status === 403 ? 'denied' : 'error';
}
