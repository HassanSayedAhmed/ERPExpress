import { Routes } from '@angular/router';
import { ForgotPassword, Invitation, NotBuilt, SignIn, signedIn } from '@erp/ui';
import { AdminShell } from './shell/shell';

const data = { app: 'admin' };

export const routes: Routes = [
  { path: 'sign-in', component: SignIn, data },
  { path: 'forgot-password', component: ForgotPassword, data },
  { path: 'invitations/:code', component: Invitation, data },
  {
    path: '',
    component: AdminShell,
    canActivate: [signedIn],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'home' },
      { path: 'settings', pathMatch: 'full', redirectTo: 'settings/catalogue' },
      {
        path: 'settings/catalogue',
        loadComponent: () => import('./settings/list/list').then((m) => m.SettingList),
      },
      { path: ':group', component: NotBuilt },
    ],
  },
  { path: '**', redirectTo: '' },
];
