import { NavGroup } from '@erp/ui';

/** The menu of the administration (SH-15). */
export const groups: readonly NavGroup[] = [
  { key: 'home', icon: 'home' },
  { key: 'companies', icon: 'shop' },
  { key: 'services', icon: 'layers' },
  { key: 'money', icon: 'wallet' },
  { key: 'operations', icon: 'cycle' },
  { key: 'partners', icon: 'people' },
];

export const foot: readonly NavGroup[] = [
  { key: 'team', icon: 'people' },
  { key: 'log', icon: 'note' },
  { key: 'settings', icon: 'gear', items: ['catalogue'] },
];
