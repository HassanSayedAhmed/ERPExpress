import { NgTemplateOutlet } from '@angular/common';
import {
  Component,
  Directive,
  TemplateRef,
  computed,
  contentChild,
  contentChildren,
  inject,
  input,
  model,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslocoPipe } from '@erp/texts';
import { Choice } from './fields';
import { Formats, ValueKind } from './formats';
import { Icon } from './icon';

/** A row of the API. The names of its fields are the keys of the columns. */
export type Row = Record<string, unknown> & { id: string };

export type Tone = 'ok' | 'warn' | 'err' | 'info' | 'plain';

export interface TableColumn {
  key: string;
  name: string;
  kind: ValueKind;
  canSort?: boolean;
  /** The words of a choice. */
  choices?: readonly Choice[];
  /** The colour of each choice. The words always say it too. */
  tones?: Readonly<Record<string, Tone>>;
}

/** Draws the cells of one column in its own way: `<ng-template erpCell="customer" let-row let-value="value">`. */
@Directive({ selector: 'ng-template[erpCell]' })
export class CellTemplate {
  readonly column = input.required<string>({ alias: 'erpCell' });
  readonly template = inject<TemplateRef<{ $implicit: Row; value: unknown }>>(TemplateRef);

  static ngTemplateContextGuard(
    _: CellTemplate,
    _context: unknown,
  ): _context is { $implicit: Row; value: unknown } {
    return true;
  }
}

/** The buttons of a row, in a last column. */
@Directive({ selector: 'ng-template[erpRowActions]' })
export class RowActions {
  readonly template = inject<TemplateRef<{ $implicit: Row }>>(TemplateRef);

  static ngTemplateContextGuard(_: RowActions, _context: unknown): _context is { $implicit: Row } {
    return true;
  }
}

/** The one table (DS-17). The first column names the row and stays in its place when the table is wider than the screen. */
@Component({
  selector: 'erp-table',
  imports: [Icon, NgTemplateOutlet, RouterLink, TranslocoPipe],
  template: `
    <div class="scroll" role="region" tabindex="0" [attr.aria-label]="name()">
      <table class="tbl" [class.dense]="dense()" [attr.aria-busy]="busy()">
        <thead>
          <tr>
            @if (canSelect()) {
              <th scope="col" class="pick">
                <label class="tap">
                  <input
                    type="checkbox"
                    [checked]="all()"
                    [indeterminate]="some() && !all()"
                    [attr.aria-label]="'table.pick_all' | transloco"
                    (change)="pickAll()"
                  />
                </label>
              </th>
            }
            @for (column of columns(); track column.key; let first = $first) {
              <th
                scope="col"
                [class.first]="first"
                [class.figure]="isFigure(column)"
                [attr.aria-sort]="
                  sort() === column.key
                    ? 'ascending'
                    : sort() === '-' + column.key
                      ? 'descending'
                      : null
                "
              >
                @if (column.canSort) {
                  <button type="button" class="sort" (click)="turn(column.key)">
                    {{ column.name }}
                    @if (sort() === column.key || sort() === '-' + column.key) {
                      <erp-icon class="small" [name]="sort() === column.key ? 'up' : 'down'" />
                    }
                  </button>
                } @else {
                  {{ column.name }}
                }
              </th>
            }
            @if (actions()) {
              <th scope="col">
                <span class="sr">{{ 'table.actions' | transloco }}</span>
              </th>
            }
          </tr>
        </thead>
        <tbody>
          @for (row of rows(); track row.id) {
            <tr [class.sel]="picked().has(row.id)">
              @if (canSelect()) {
                <td class="pick">
                  <label class="tap">
                    <input
                      type="checkbox"
                      [checked]="picked().has(row.id)"
                      [attr.aria-label]="('table.pick' | transloco) + ' ' + show(columns()[0], row)"
                      (change)="pick(row.id)"
                    />
                  </label>
                </td>
              }
              @for (column of columns(); track column.key; let first = $first) {
                @if (first) {
                  <th scope="row" class="first">
                    @if (link(); as to) {
                      <a [routerLink]="to(row)"
                        ><ng-container
                          [ngTemplateOutlet]="cell"
                          [ngTemplateOutletContext]="{ column, row }"
                      /></a>
                    } @else {
                      <ng-container
                        [ngTemplateOutlet]="cell"
                        [ngTemplateOutletContext]="{ column, row }"
                      />
                    }
                  </th>
                } @else {
                  <td [class.figure]="isFigure(column)">
                    <ng-container
                      [ngTemplateOutlet]="cell"
                      [ngTemplateOutletContext]="{ column, row }"
                    />
                  </td>
                }
              }
              @if (actions(); as buttons) {
                <td>
                  <ng-container
                    [ngTemplateOutlet]="buttons.template"
                    [ngTemplateOutletContext]="{ $implicit: row }"
                  />
                </td>
              }
            </tr>
          }
        </tbody>
      </table>
    </div>
    <ng-template #cell let-column="column" let-row="row">
      @if (own().get(column.key); as template) {
        <ng-container
          [ngTemplateOutlet]="template"
          [ngTemplateOutletContext]="{ $implicit: row, value: row[column.key] }"
        />
      } @else if (row[column.key] === null || row[column.key] === undefined) {
        <span class="muted" aria-hidden="true">—</span>
        <span class="sr">{{ 'table.nothing' | transloco }}</span>
      } @else if (column.kind === 'choice') {
        <span class="badge" [class]="column.tones?.[row[column.key]] ?? 'plain'">{{
          show(column, row)
        }}</span>
      } @else if (column.kind === 'yes_no') {
        {{ (row[column.key] ? 'value.yes' : 'value.no') | transloco }}
      } @else {
        <bdi [class.num]="column.kind !== 'text'">{{ show(column, row) }}</bdi>
      }
    </ng-template>
  `,
  styles: `
    :host {
      display: block;
      min-width: 0;
    }
    .scroll {
      /* Holds the hidden words of the far cells too. Without it they make a phone's page wider. */
      position: relative;
      /* The column that stays is over the other cells only, not over the bars of the page. */
      isolation: isolate;
      overflow-x: auto;
      border: 1px solid var(--line);
      border-radius: var(--radius-lg);
    }
    .tbl {
      border: 0;
    }
    .tbl[aria-busy='true'] tbody {
      opacity: 0.5;
    }
    .first {
      position: sticky;
      inset-inline-start: 0;
      z-index: 1;
      min-width: 120px;
      background: var(--bg);
    }
    tbody .first {
      font-weight: 600;
    }
    thead .first {
      background: var(--surface);
    }
    @media (hover: hover) {
      tbody tr:not(.sel):hover > * {
        background: var(--surface);
      }
    }
    .sel > * {
      background: var(--accent-soft);
    }
    /* The amber mark has the colour of a chosen row, so there every mark is on white. */
    .sel .badge {
      background: var(--bg);
    }
    /* Digits are written from the left in both languages. In Arabic the start already lines up their units. */
    :host-context([dir='ltr']) .tbl .figure {
      text-align: end;
    }
    .tbl .pick {
      width: 44px;
      padding: 0;
    }
    .tap {
      display: grid;
      place-items: center;
      min-width: 44px;
      min-height: 44px;
      cursor: pointer;
    }
    .sort {
      display: inline-flex;
      align-items: center;
      gap: 4px;
      min-height: 44px;
      margin-block: -12px;
      padding: 0;
      border: 0;
      background: none;
      font: inherit;
      cursor: pointer;
    }
    .sort:hover {
      color: var(--ink);
      text-decoration: underline;
      text-underline-offset: 3px;
    }
    td,
    th {
      white-space: nowrap;
    }
  `,
})
export class Table {
  private readonly formats = inject(Formats);

  /** What the table holds, for a screen reader. */
  readonly name = input.required<string>();
  readonly columns = input.required<readonly TableColumn[]>();
  readonly rows = input.required<readonly Row[]>();
  /** Where the name of a row leads, as for a routerLink. */
  readonly link = input<((row: Row) => string | readonly unknown[]) | null>(null);
  readonly busy = input(false);
  readonly dense = input(false);
  readonly canSelect = input(false);
  readonly picked = model<ReadonlySet<string>>(new Set());
  /** A column, with «-» in front for the largest first, as in the API. */
  readonly sort = model('');

  private readonly cells = contentChildren(CellTemplate);
  protected readonly actions = contentChild(RowActions);
  /** A list around this table hands its own templates down. */
  readonly templates = input<readonly CellTemplate[]>([]);
  protected readonly own = computed(
    () => new Map([...this.templates(), ...this.cells()].map((c) => [c.column(), c.template])),
  );
  protected readonly some = computed(() => this.rows().some((r) => this.picked().has(r.id)));
  protected readonly all = computed(
    () => this.rows().length > 0 && this.rows().every((r) => this.picked().has(r.id)),
  );

  protected isFigure({ kind }: TableColumn): boolean {
    return kind === 'number' || kind === 'money';
  }

  protected show(column: TableColumn, row: Row): string {
    return this.formats.show(column.kind, row[column.key], column.choices);
  }

  /** Up, then down, then the order of the list itself. */
  protected turn(key: string): void {
    this.sort.set(this.sort() === key ? `-${key}` : this.sort() === `-${key}` ? '' : key);
  }

  protected pick(id: string): void {
    const picked = new Set(this.picked());
    if (!picked.delete(id)) {
      picked.add(id);
    }

    this.picked.set(picked);
  }

  /** Only the rows of this page. What was chosen on another page stays. */
  protected pickAll(): void {
    const picked = new Set(this.picked());
    const add = !this.all();
    for (const { id } of this.rows()) {
      if (add) {
        picked.add(id);
      } else {
        picked.delete(id);
      }
    }

    this.picked.set(picked);
  }
}
