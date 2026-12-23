import { NavGroup } from '@erp/ui';

/** The menu of a company with every service (SH-03), in the order of the money. */
export const groups: readonly NavGroup[] = [
  { key: 'home', icon: 'home', inBar: true },
  {
    key: 'sales',
    icon: 'receipt',
    inBar: true,
    items: ['orders', 'quotes', 'invoices', 'customers', 'agents', 'prices', 'returns'],
  },
  {
    key: 'delivery',
    icon: 'truck',
    items: [
      'today',
      'assign',
      'pickup',
      'returns',
      'between',
      'couriers',
      'cash',
      'carriers',
      'areas',
    ],
  },
  {
    key: 'stock',
    icon: 'box',
    inBar: true,
    items: ['products', 'levels', 'transfers', 'counts', 'vendors', 'orders', 'receipts', 'bills'],
  },
  {
    key: 'accounts',
    icon: 'book',
    inBar: true,
    items: ['money', 'cash', 'payments', 'balances', 'entries', 'tax', 'reports', 'close'],
  },
  { key: 'store', icon: 'shop' },
  { key: 'reports', icon: 'chart' },
];

export const foot: readonly NavGroup[] = [
  { key: 'settings', icon: 'gear' },
  { key: 'help', icon: 'help' },
];
