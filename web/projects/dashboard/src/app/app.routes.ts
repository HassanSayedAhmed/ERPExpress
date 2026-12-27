import { Routes } from '@angular/router';
import { ForgotPassword, Invitation, More, NotBuilt, SignIn, signedIn } from '@erp/ui';
import { Companies } from './companies';
import { foot, groups } from './shell/nav';
import { CompanyShell } from './shell/shell';

declare const ngDevMode: unknown;

const data = { app: 'dashboard' };

/** The page of the shared parts, for the people who build the screens. The real build has no trace of it. */
const parts: Routes =
  typeof ngDevMode === 'undefined' || ngDevMode
    ? [{ path: 'parts', loadComponent: () => import('./parts').then((m) => m.Parts) }]
    : [];

export const routes: Routes = [
  { path: 'sign-in', component: SignIn, data },
  { path: 'forgot-password', component: ForgotPassword, data },
  { path: 'invitations/:code', component: Invitation, data },
  {
    path: '',
    pathMatch: 'full',
    component: Companies,
    canActivate: [signedIn],
    data: { ...data, enterOnlyOne: true },
  },
  { path: 'companies', component: Companies, canActivate: [signedIn], data },
  {
    path: 'c/:company',
    component: CompanyShell,
    canActivate: [signedIn],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'home' },
      {
        path: 'more',
        component: More,
        data: { groups: [...groups.filter((g) => !g.inBar), ...foot] },
      },
      ...parts,
      { path: ':group', component: NotBuilt },
      { path: ':group/:item', component: NotBuilt },
    ],
  },
  { path: '**', redirectTo: '' },
];
