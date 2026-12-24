import { Routes } from '@angular/router';
import { ForgotPassword, Invitation, More, NotBuilt, SignIn, signedIn } from '@erp/ui';
import { Companies } from './companies';
import { foot, groups } from './shell/nav';
import { CompanyShell } from './shell/shell';

const data = { app: 'dashboard' };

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
      { path: ':group', component: NotBuilt },
      { path: ':group/:item', component: NotBuilt },
    ],
  },
  { path: '**', redirectTo: '' },
];
