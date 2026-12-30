import { Page, adminSession, dashboard, expect, ownerSession, test } from '../kit/test';
import { companyOf, save } from './admin';

const config = '/api/app/config';

/** The admin changes «شكل الخدمة المقفولة» for Volt, with the real calls of the settings screen. */
async function change(page: Page, style: 'hidden' | 'shown_locked'): Promise<void> {
  const own = await page.context().browser()!.newContext({ storageState: adminSession });
  const scopeId = await companyOf(own.request, 'volt');
  await save(own.request, { op: 'set_value', key: 'feature.closed_style', level: 'company', scopeId, value: style });
  await own.close();
}

const isConfig = (address: string) => new URL(address).pathname === config;
const versionOf = async (answer: { json(): Promise<unknown> }) => ((await answer.json()) as { configVersion: string }).configVersion;

test.describe('the settings of an open screen', () => {
  test.use({ storageState: ownerSession });

  test('a change reaches the screen by itself, over the open connection', async ({ page }) => {
    const socket = page.waitForEvent('websocket', (s) => s.url().includes('/api/live/config?company=volt'));
    const first = page.waitForResponse((r) => isConfig(r.url()));
    await page.goto(`${dashboard}/c/volt/home`);
    const before = await versionOf(await first);
    // The first message of the server: the connection is open, and this page is in the group of its company.
    await (await socket).waitForEvent('framereceived', (f) => String(f.payload).includes('config_version'));

    const again = page.waitForResponse((r) => isConfig(r.url()), { timeout: 15_000 });
    await change(page, 'shown_locked');
    expect(await versionOf(await again)).not.toBe(before);
    await change(page, 'hidden');
  });

  test('without the connection, the header of any answer is enough, and an old answer asks nothing', async ({ page }) => {
    await page.routeWebSocket(/\/api\/live\/config/, (ws) => ws.close());
    // The other tests change the same company, so this one says itself which version each answer has.
    const has = '10.20.a0';
    let inHeader = has;
    let asked = 0;
    await page.route(/\/api\/app\//, async (route) => {
      const answer = await route.fetch();
      if (isConfig(route.request().url())) {
        asked++;
        await route.fulfill({ json: { ...((await answer.json()) as object), configVersion: has }, headers: { 'x-config-version': has } });
      } else {
        await route.fulfill({ response: answer, headers: { ...answer.headers(), 'x-config-version': inHeader } });
      }
    });
    const open = async (version: string) => {
      [asked, inHeader] = [0, version];
      await page.goto(`${dashboard}/c/volt/parts`);
      await expect(page.getByRole('row')).toHaveCount(51);
      await page.waitForTimeout(500);
    };

    // An older one: the platform part decides, then the company, then the planned start.
    for (const old of [has, '9.99.ff', '10.19.ff', '10.20.9f']) {
      await open(old);
      expect(asked, old).toBe(1);
    }

    for (const newer of ['11.0.0', '10.21.0', '10.20.a1']) {
      await open(newer);
      // The server stays behind here. The page asked again at once, and then waits: it does not run in a circle.
      expect(asked, newer).toBe(2);
    }
  });
});
