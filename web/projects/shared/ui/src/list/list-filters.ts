import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, DestroyRef, computed, effect, inject, signal } from '@angular/core';
import { TranslocoPipe, TranslocoService } from '@erp/texts';
import { DateField } from '../date-field';
import { DialogFrame } from '../dialog';
import { Field } from '../field';
import { Chips } from '../fields';
import { Formats } from '../formats';
import { TableColumn } from '../table';
import { Filters, withFilter } from './list-query';

export interface FiltersData {
  columns: readonly TableColumn[];
  filters: Filters;
  count: (filters: Filters) => Promise<number>;
}

/** «فلاتر أكتر»: every column that can be filtered. Nothing changes in the list until the person says so. */
@Component({
  selector: 'erp-list-filters',
  imports: [Chips, DateField, DialogFrame, Field, TranslocoPipe],
  template: `
    <erp-dialog [title]="'list.filters' | transloco">
      @for (column of data.columns; track column.key) {
        <section>
          <h3 class="t-caption muted">{{ column.name }}</h3>
          @switch (column.kind) {
            @case ('choice') {
              <erp-chips
                [many]="true"
                [label]="column.name"
                [choices]="column.choices ?? []"
                [value]="values(column.key)"
                (valueChange)="set(column.key, $event)"
              />
            }
            @case ('yes_no') {
              <erp-chips
                [label]="column.name"
                [choices]="yesNo()"
                [value]="values(column.key)"
                (valueChange)="set(column.key, $event)"
              />
            }
            @case ('text') {
              <erp-field
                [name]="column.key"
                [label]="'list.exactly' | transloco"
                [value]="values(column.key)[0] ?? ''"
                (valueChange)="setOne(column.key, $event)"
              />
            }
            @case ('number') {
              <div class="two">
                @for (end of ends; track end.how) {
                  <erp-field
                    inputmode="decimal"
                    [ltr]="true"
                    [name]="column.key + end.how"
                    [label]="end.name | transloco"
                    [error]="
                      wrong().has(column.key + end.how) ? ('list.not_number' | transloco) : ''
                    "
                    [value]="values(column.key + end.how)[0] ?? ''"
                    (valueChange)="setNumber(column.key + end.how, $event)"
                  />
                }
              </div>
            }
            @default {
              <div class="two">
                @for (end of ends; track end.how) {
                  <erp-date
                    [label]="end.name | transloco"
                    [value]="day(column.key + end.how)"
                    (valueChange)="setOne(column.key + end.how, $event)"
                  />
                }
              </div>
            }
          }
        </section>
      }
      <button
        dialogActions
        type="button"
        class="btn btn-primary"
        [disabled]="wrong().size > 0"
        (click)="use()"
      >
        {{
          count() === null
            ? ('list.show' | transloco)
            : ('list.show_count' | transloco: { count: formats.number(count() ?? 0) })
        }}
      </button>
      <button dialogActions type="button" class="btn btn-ghost" (click)="clear()">
        {{ 'list.clear_all' | transloco }}
      </button>
    </erp-dialog>
  `,
  styles: `
    section {
      display: grid;
      gap: 8px;
    }
    .two {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 8px;
      align-items: start;
    }
  `,
})
export class ListFilters {
  private readonly ref = inject<DialogRef<Filters>>(DialogRef);
  private readonly texts = inject(TranslocoService);
  protected readonly formats = inject(Formats);
  protected readonly data = inject<FiltersData>(DIALOG_DATA);
  protected readonly ends = [
    { how: '.gte', name: 'list.from' },
    { how: '.lte', name: 'list.to' },
  ];

  protected readonly filters = signal<Filters>(this.data.filters);
  protected readonly wrong = signal<ReadonlySet<string>>(new Set());
  protected readonly count = signal<number | null>(null);
  protected readonly yesNo = computed(() => [
    { value: 'true', name: this.texts.translate('value.yes') },
    { value: 'false', name: this.texts.translate('value.no') },
  ]);
  private timer: ReturnType<typeof setTimeout> | undefined;

  constructor() {
    effect(() => {
      const filters = this.filters();
      clearTimeout(this.timer);
      this.count.set(null);
      this.timer = setTimeout(() => {
        // Without a number the button still works.
        this.data.count(filters).then(
          (count) => filters === this.filters() && this.count.set(count),
          () => undefined,
        );
      }, 300);
    });
    inject(DestroyRef).onDestroy(() => clearTimeout(this.timer));
  }

  protected values(name: string): readonly string[] {
    return this.filters()[name] ?? [];
  }

  /** A saved view can hold a moment. The box shows its day. */
  protected day(name: string): string {
    return this.values(name)[0]?.slice(0, 10) ?? '';
  }

  protected set(name: string, values: readonly string[]): void {
    this.filters.update((now) => withFilter(now, name, values));
  }

  protected setOne(name: string, value: string): void {
    this.set(name, value ? [value] : []);
  }

  protected setNumber(name: string, typed: string): void {
    const text = typed
      .trim()
      .replace(/[٠-٩]/g, (d) => String('٠١٢٣٤٥٦٧٨٩'.indexOf(d)))
      .replace(/٫/g, '.')
      .replace(/[,٬]/g, '');
    const isRight = /^(-?\d+(\.\d+)?)?$/.test(text);
    this.wrong.update((now) => {
      const next = new Set(now);
      if (isRight) {
        next.delete(name);
      } else {
        next.add(name);
      }
      return next;
    });
    if (isRight) {
      this.setOne(name, text);
    }
  }

  protected clear(): void {
    this.wrong.set(new Set());
    this.filters.set({});
  }

  protected use(): void {
    this.ref.close(this.filters());
  }
}
