import {
  HttpErrorResponse,
  HttpHeaders,
  HttpInterceptorFn,
  HttpResponse,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { ConfigVersion } from '@erp/config';
import { Language } from '@erp/texts';
import { tap } from 'rxjs';
import { CurrentCompany } from './session';

/** Says who and where on every call, and brings a person without a session to the sign-in page. */
export const callContext: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/api/')) {
    return next(request);
  }

  const router = inject(Router);
  const version = inject(ConfigVersion);
  const company = inject(CurrentCompany).code();
  let headers = request.headers.set('Accept-Language', inject(Language).current());
  const ofCompany = company !== null && request.url.startsWith('/api/app/');
  if (ofCompany) {
    headers = headers.set('X-Tenant', company);
  }

  const read = (answer: HttpHeaders) => {
    const value = answer.get('X-Config-Version');
    // A call without a company has the version of the platform. It says nothing about the settings of this company.
    if (value !== null && ofCompany) {
      version.seen(company, value);
    }
  };
  return next(request.clone({ headers })).pipe(
    tap({
      next: (event) => {
        if (event instanceof HttpResponse) {
          read(event.headers);
        }
      },
      error: (error: unknown) => {
        if (!(error instanceof HttpErrorResponse)) {
          return;
        }

        read(error.headers);
        const code = (error.error as { code?: string } | null)?.code;
        const noSession =
          error.status === 401 && (code === 'not_signed_in' || code === 'second_factor_needed');
        // While a page opens, its guard decides, because it knows where the person is going.
        if (
          noSession &&
          router.currentNavigation() === null &&
          !router.url.startsWith('/sign-in')
        ) {
          void router.navigate(['/sign-in'], { queryParams: { back: router.url } });
        }
      },
    }),
  );
};
