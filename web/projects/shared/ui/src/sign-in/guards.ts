import { inject } from '@angular/core';
import { CanActivateFn, RedirectCommand, Router } from '@angular/router';
import { Session, problemOf } from '@erp/api';

/** Opens a page only for a person with a session. The server checks again on every call: this is only for the way. */
export const signedIn: CanActivateFn = async (_, state) => {
  const session = inject(Session);
  const router = inject(Router);
  try {
    await session.myCompanies();
    return true;
  } catch (error) {
    // Any other fault: the page opens and shows the fault itself.
    return problemOf(error).status === 401
      ? new RedirectCommand(
          router.createUrlTree(['/sign-in'], {
            queryParams: state.url === '/' ? {} : { back: state.url },
          }),
        )
      : true;
  }
};
