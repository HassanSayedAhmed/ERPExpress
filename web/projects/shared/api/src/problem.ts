import { HttpErrorResponse } from '@angular/common/http';
import { components } from './foundation';

export type Problem = Pick<components['schemas']['Problem'], 'code'> & {
  title: string;
  status: number;
  detail?: string | null;
  fields?: Record<string, string> | null;
  /** Who saved first, and when, for `changed_by_other`. */
  changedBy?: string | null;
  changedAt?: string | null;
};

/** One shape for every fault, also when the server cannot be reached. The title is in the language of the person. */
export function problemOf(error: unknown): Problem {
  if (error instanceof HttpErrorResponse) {
    const body: unknown = error.error;
    if (typeof body === 'object' && body !== null && 'code' in body && 'title' in body) {
      return body as Problem;
    }

    return {
      code: error.status === 0 || error.status >= 502 ? 'offline' : 'unexpected',
      title: '',
      status: error.status,
    };
  }

  throw error;
}

/** What a page shows in place of its content. A resource wraps the fault that it got. */
export function faultKind(error: Error | undefined): 'offline' | 'error' | null {
  if (error === undefined) {
    return null;
  }

  return problemOf(error instanceof HttpErrorResponse ? error : (error.cause ?? error)).code ===
    'offline'
    ? 'offline'
    : 'error';
}
