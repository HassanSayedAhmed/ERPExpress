import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { components } from '@erp/api';
import { firstValueFrom } from 'rxjs';
import { Filters, ListQuery, toCall } from './list-query';

type Schemas = components['schemas'];
export type ListInfo = Schemas['ListInfo'];
export type ListColumnInfo = ListInfo['columns'][number];

export interface SavedView {
  id: string;
  name: string;
  shared: boolean;
  canChange: boolean;
  filters: Filters;
  columns: readonly string[] | null;
  sort: string | null;
}

export interface BulkLine {
  id: string;
  state: 'done' | 'refused' | 'not_run';
  code: string | null;
  title: string | null;
}

export const NextCursor = 'X-Next-Cursor';
export const TotalCount = 'X-Total-Count';

const path = encodeURIComponent;

/** The shared calls of every list. The rows come from the address of the module. */
@Injectable({ providedIn: 'root' })
export class ListApi {
  private readonly http = inject(HttpClient);

  info(list: string): Promise<ListInfo> {
    return firstValueFrom(this.http.get<ListInfo>(`/api/app/lists/${path(list)}`));
  }

  views(list: string): Promise<SavedView[]> {
    return firstValueFrom(this.http.get<SavedView[]>(this.view(list)));
  }

  /** A new view, or the one with this id with new content. */
  saveView(
    list: string,
    id: string | null,
    name: string,
    shared: boolean,
    query: ListQuery,
  ): Promise<SavedView> {
    const body = { name, shared, ...query };
    return firstValueFrom(
      id === null
        ? this.http.post<SavedView>(this.view(list), body)
        : this.http.put<SavedView>(this.view(list, id), body),
    );
  }

  async deleteView(list: string, id: string): Promise<void> {
    await firstValueFrom(this.http.delete(this.view(list, id)));
  }

  /** How many rows a filter would leave, before the person uses it. */
  async count(rows: string, query: ListQuery, search: string): Promise<number> {
    const call = toCall({ ...query, sort: '' }, search);
    call.set('limit', '1');
    const answer = await firstValueFrom(
      this.http.get(`${rows}?${call.toString()}`, { observe: 'response' }),
    );
    return Number(answer.headers.get(TotalCount));
  }

  run(list: string, action: string, ids: readonly string[], input: unknown): Promise<BulkLine[]> {
    return firstValueFrom(
      this.http.post<BulkLine[]>(`/api/app/lists/${path(list)}/actions/${path(action)}`, {
        ids,
        input,
      }),
    );
  }

  /** The file, with the name that the server gave it. */
  async export(
    list: string,
    query: ListQuery,
    columns: readonly string[],
    search: string,
    format: 'xlsx' | 'csv',
  ): Promise<{ name: string; file: Blob }> {
    const call = toCall(query, search);
    call.set('format', format);
    call.set('columns', columns.join(','));
    try {
      const answer = await firstValueFrom(
        this.http.get(`/api/app/lists/${path(list)}/export?${call.toString()}`, {
          observe: 'response',
          responseType: 'blob',
        }),
      );
      return {
        name: nameOf(answer.headers) ?? `${list}.${format}`,
        file: answer.body ?? new Blob(),
      };
    } catch (error) {
      throw await readable(error);
    }
  }

  private view(list: string, id?: string): string {
    return `/api/app/saved-views/${path(list)}${id === undefined ? '' : `/${path(id)}`}`;
  }
}

function nameOf(headers: HttpHeaders): string | undefined {
  return /filename="?([^";]+)"?/.exec(headers.get('Content-Disposition') ?? '')?.[1];
}

/** A call for a file gets its fault as a file too. This reads it, so the person sees the words of the server. */
async function readable(error: unknown): Promise<unknown> {
  if (!(error instanceof HttpErrorResponse) || !(error.error instanceof Blob)) {
    return error;
  }

  let body: unknown = null;
  try {
    body = JSON.parse(await error.error.text());
  } catch {
    // Not from our server. The status is enough.
  }

  return new HttpErrorResponse({
    error: body,
    headers: error.headers,
    status: error.status,
    statusText: error.statusText,
    url: error.url ?? undefined,
  });
}
