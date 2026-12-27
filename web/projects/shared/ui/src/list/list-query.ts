import { ParamMap } from '@angular/router';

/** The names are those of the API: a column, or a column with a comparison, such as `cod.gte`. */
export type Filters = Readonly<Record<string, readonly string[]>>;

export interface ListQuery {
  filters: Filters;
  /** Empty: the newest first. */
  sort: string;
  /** Null: the columns that the list shows at the start. */
  columns: readonly string[] | null;
}

export const emptyQuery: ListQuery = { filters: {}, sort: '', columns: null };

const Prefix = 'f.';
/** For a view that the person changed. Without it, the address of the view opens the view as it was saved. */
const Changed = 'changed';

const comparisons = ['gte', 'gt', 'lte', 'lt', 'ne', 'empty', 'filled'];

/** `cod.gte` → cod and gte. A key can have a dot itself, such as a custom field. */
export function splitFilter(name: string): { column: string; how: string } {
  const dot = name.lastIndexOf('.');
  const how = name.slice(dot + 1);
  return dot > 0 && comparisons.includes(how)
    ? { column: name.slice(0, dot), how }
    : { column: name, how: 'is' };
}

/** A filter without a value is not a filter. */
export function withFilter(filters: Filters, name: string, values: readonly string[]): Filters {
  const { [name]: _, ...rest } = filters;
  return values.length > 0 ? { ...rest, [name]: values } : rest;
}

function text(query: ListQuery): string {
  const filters = Object.entries(query.filters)
    .map(([name, values]) => [name, ...[...values].sort()])
    .sort((a, b) => (a[0] < b[0] ? -1 : 1));
  return JSON.stringify([filters, query.sort, query.columns]);
}

export function sameQuery(a: ListQuery, b: ListQuery): boolean {
  return text(a) === text(b);
}

/** The query of the API. URLSearchParams also writes «+» right, as in the phone number +20. */
export function toCall(query: Omit<ListQuery, 'columns'>, search = ''): URLSearchParams {
  const call = new URLSearchParams();
  if (search.trim()) {
    call.set('q', search.trim());
  }

  if (query.sort) {
    call.set('sort', query.sort);
  }

  for (const [name, values] of Object.entries(query.filters)) {
    for (const value of values) {
      call.append(name, value);
    }
  }

  return call;
}

/**
 * The address of the page, so that a reload, the back button and a copied link open the same list.
 * What was typed in the search box is not in it: it can be the phone of a customer.
 */
export function toAddress(
  query: ListQuery,
  view: string | null,
  isChanged: boolean,
): URLSearchParams {
  const address = new URLSearchParams();
  if (view) {
    address.set('view', view);
  }

  if (!isChanged) {
    return address;
  }

  if (view) {
    address.set(Changed, '1');
  }

  for (const [name, value] of toCall(query)) {
    address.append(name === 'sort' ? 'sort' : Prefix + name, value);
  }

  if (query.columns) {
    address.set('columns', query.columns.join(','));
  }

  return address;
}

/** Null when the address says nothing about the list, or only which view. */
export function fromAddress(address: ParamMap): ListQuery | null {
  const names = address.keys.filter((k) => k.startsWith(Prefix));
  const columns = address.get('columns');
  if (!names.length && !address.has('sort') && columns === null && !address.has(Changed)) {
    return null;
  }

  return {
    filters: Object.fromEntries(names.map((n) => [n.slice(Prefix.length), address.getAll(n)])),
    sort: address.get('sort') ?? '',
    columns: columns?.split(',').filter(Boolean) ?? null,
  };
}

export function isOfList(name: string): boolean {
  return name.startsWith(Prefix) || ['view', 'sort', 'columns', Changed].includes(name);
}
