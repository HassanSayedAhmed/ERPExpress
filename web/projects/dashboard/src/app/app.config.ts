import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import {
  ActivatedRouteSnapshot,
  BaseRouteReuseStrategy,
  RouteReuseStrategy,
  provideRouter,
  withComponentInputBinding,
} from '@angular/router';
import { callContext } from '@erp/api';
import { provideTexts } from '@erp/texts';
import { routes } from './app.routes';

/** Another company is another page. Otherwise the rows of the first company could stay on the screen in the second. */
class NewPageForEachCompany extends BaseRouteReuseStrategy {
  override shouldReuseRoute(next: ActivatedRouteSnapshot, now: ActivatedRouteSnapshot): boolean {
    return super.shouldReuseRoute(next, now) && next.params['company'] === now.params['company'];
  }
}

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    { provide: RouteReuseStrategy, useClass: NewPageForEachCompany },
    provideHttpClient(withInterceptors([callContext])),
    provideTexts(),
  ],
};
