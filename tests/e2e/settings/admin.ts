import { APIRequestContext, expect } from '@playwright/test';
import { randomUUID } from 'node:crypto';
import { admin } from '../kit/test';

export interface Item {
  op: string;
  key: string;
  level: string;
  scopeId?: string;
  value?: unknown;
}

/** The number of a company, as the address of the settings page has it. */
export async function companyOf(request: APIRequestContext, code: string): Promise<string> {
  const answer = await request.get(`${admin}/api/admin/setting-places?q=${code}`);
  const { companies } = (await answer.json()) as { companies: { tenantId: string; code: string }[] };
  return companies.find((c) => c.code === code)!.tenantId;
}

/** What the admin does on the screen, without the screen. Two runs can meet, and then one looks again, as a person would. */
export async function save(request: APIRequestContext, item: Item, reason = 'اختبار'): Promise<void> {
  await expect
    .poll(async () => {
      const tenantIds = item.level === 'company' ? [item.scopeId] : [];
      const seen = await request.post(`${admin}/api/admin/setting-changes/preview`, { data: { items: [item], tenantIds } });
      const { previewToken } = (await seen.json()) as { previewToken: string };
      const headers = { 'Idempotency-Key': randomUUID() };
      return (await request.post(`${admin}/api/admin/setting-changes`, { data: { previewToken, reason }, headers })).status();
    })
    .toBe(201);
}
