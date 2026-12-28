import { readFileSync } from 'node:fs';
import { Page, dashboard, expect, expectGoodPage, ownerSession, test } from '../kit/test';

const address = `${dashboard}/c/volt/parts`;
const rows = (page: Page) => page.locator('erp-table tbody tr');
const first = (page: Page) => rows(page).first().getByRole('rowheader');
/** A word with its values in it, as the page shows it. */
const fill = (text: string, values: Record<string, string | number>) => text.replace(/{{\s*(\w+)\s*}}/g, (_, name: string) => String(values[name]));

test.describe('the shared list', () => {
  test.use({ storageState: ownerSession });

  test.beforeEach(async ({ page }) => {
    await page.goto(address);
    await expect(rows(page)).toHaveCount(50);
  });

  test('moves between the pages and sorts', async ({ page, words }) => {
    await expect(page.getByText(fill(words('list.total'), { total: 120 }))).toBeVisible();
    await expect(first(page)).toHaveText('SH-0120');
    await page.getByRole('button', { name: words('list.page_after') }).click();
    await expect(first(page)).toHaveText('SH-0070');
    await page.getByRole('button', { name: words('list.page_after') }).click();
    await expect(rows(page)).toHaveCount(20);
    await expect(page.getByText(fill(words('list.page'), { page: 3, pages: 3 }))).toBeVisible();
    await expect(page.getByRole('button', { name: words('list.page_after') })).toBeDisabled();
    await page.getByRole('button', { name: words('list.page_before') }).click();
    await expect(first(page)).toHaveText('SH-0070');

    const code = page.getByRole('columnheader').nth(1);
    await code.getByRole('button').click();
    await expect(code).toHaveAttribute('aria-sort', 'ascending');
    await expect(first(page)).toHaveText('SH-0001');
    await expect(page.getByText(fill(words('list.page'), { page: 1, pages: 3 }))).toBeVisible();
    await expect(page).toHaveURL(/sort=code/);
    await expect(first(page).getByRole('link')).toHaveAttribute('href', /\/c\/volt\/sales\/.+/);
  });

  test('keeps the menu beside a long list, and the mark of a chosen row can be seen', async ({ page, words }) => {
    const row = rows(page).filter({ has: page.locator('.badge.warn') }).first();
    await row.getByRole('checkbox').check();
    // Its own amber is almost the colour of a chosen row.
    await expect(row.locator('.badge')).toHaveCSS('background-color', 'rgb(255, 255, 255)');

    await page.evaluate(() => scrollTo(0, document.body.scrollHeight));
    await expect(page.getByRole('navigation', { name: words('shell.menu') }).getByRole('link').first()).toBeInViewport();
    await expect(page.getByRole('navigation', { name: words('shell.foot') }).getByRole('link').last()).toBeInViewport();
  });

  test('filters, says which filters are on, and keeps them after a reload', async ({ page, words, lang }) => {
    const state = lang === 'ar' ? 'الحالة' : 'State';
    await page.locator('.tools').getByRole('button', { name: state }).click();
    await page.getByRole('menuitemcheckbox', { name: lang === 'ar' ? 'جديدة' : 'New' }).click();
    const chips = page.getByRole('group', { name: words('list.filters') });
    await expect(chips).toContainText(`${state}: ${lang === 'ar' ? 'جديدة' : 'New'}`);

    await page.getByRole('button', { name: words('list.more_filters') }).click();
    const drawer = page.getByRole('dialog', { name: words('list.filters') });
    // The drawer comes from the end of the page.
    const box = await drawer.boundingBox();
    expect(lang === 'ar' ? box?.x : (box?.x ?? 0) + (box?.width ?? 0)).toBe(lang === 'ar' ? 0 : 1440);
    const amount = drawer.locator('section', { has: page.getByRole('heading', { name: lang === 'ar' ? 'المبلغ' : 'Amount' }) });
    await amount.getByRole('textbox', { name: words('list.from') }).fill('abc');
    await expect(amount.getByRole('alert')).toHaveText(words('list.not_number'));
    await amount.getByRole('textbox', { name: words('list.from') }).fill('١٠٬٠٠٠');
    const show = drawer.getByRole('button', { name: new RegExp(words('list.show_count').replace('({{count}})', '\\(\\d+\\)')) });
    await expect(show).toBeVisible();
    await expectGoodPage(page, lang);
    const found = Number(/\d+/.exec(await show.innerText())?.[0]);
    await show.click();
    await expect(page.getByText(fill(words('list.total'), { total: found }))).toBeVisible();
    await expect(chips).toContainText('10,000');
    await page.reload();
    await expect(chips).toContainText('10,000');
    await expect(page.getByText(fill(words('list.total'), { total: found }))).toBeVisible();
    await chips.getByRole('button', { name: words('list.clear') }).click();
    await expect(page.getByText(fill(words('list.total'), { total: 120 }))).toBeVisible();
    await expect(page).toHaveURL(address);
  });

  test('searches without the words in the address, and a search with no result says so', async ({ page, words }) => {
    const search = page.getByRole('searchbox');
    await search.fill('SH-0012');
    await expect(rows(page)).toHaveCount(1);
    await expect(page).toHaveURL(address);
    await search.fill('no such parcel');
    await expect(page.getByRole('heading', { name: words('list.no_results') })).toBeVisible();
    await page.getByRole('button', { name: words('list.clear') }).click();
    await expect(search).toHaveValue('');
    await expect(rows(page)).toHaveCount(50);
  });

  test('shows the columns that the person wants', async ({ page, words, lang }) => {
    const fragile = page.getByRole('columnheader', { name: lang === 'ar' ? 'قابلة للكسر' : 'Fragile' });
    await expect(fragile).toHaveCount(0);
    await page.getByRole('button', { name: words('list.columns') }).click();
    await page.getByRole('menuitemcheckbox', { name: lang === 'ar' ? 'قابلة للكسر' : 'Fragile' }).click();
    await expect(fragile).toBeVisible();
    await page.goto(address);
    await expect(fragile).toBeVisible();
  });

  test('keeps a view with its name, and brings back a deleted one', async ({ page, words, lang }) => {
    const name = `parcels ${lang}`;
    const chip = (text: string) => page.getByRole('button', { name: text, exact: true });
    await page.getByRole('columnheader').nth(1).getByRole('button').click();
    await page.getByRole('button', { name: words('list.view_save') }).click();
    await page.getByRole('textbox', { name: words('list.view_name') }).fill(name);
    await expectGoodPage(page, lang);
    await page.getByRole('button', { name: words('list.view_keep'), exact: true }).click();
    await expect(chip(name)).toHaveAttribute('aria-pressed', 'true');
    await expect(page).toHaveURL(/\?view=[^&]+$/);
    await page.reload();
    await expect(chip(name)).toHaveAttribute('aria-pressed', 'true');
    await expect(first(page)).toHaveText('SH-0001');

    // A change of the view is kept only when the person says so.
    await page.getByRole('columnheader').nth(1).getByRole('button').click();
    await expect(first(page)).toHaveText('SH-0120');
    await page.getByRole('button', { name: words('list.view_update') }).click();
    await expect(page.locator('.toast')).toHaveText(words('list.view_saved'));
    await expect(page).toHaveURL(/\?view=[^&]+$/);

    const more = page.getByRole('button', { name: words('list.view_more') });
    await more.click();
    await page.getByRole('menuitem', { name: words('list.view_rename') }).click();
    await page.getByRole('textbox', { name: words('list.view_name') }).fill(`${name} 2`);
    await page.getByRole('button', { name: words('list.view_keep'), exact: true }).click();
    await expect(chip(`${name} 2`)).toBeVisible();
    await more.click();
    await page.getByRole('menuitem', { name: words('list.view_delete') }).click();
    await expect(chip(`${name} 2`)).toHaveCount(0);
    await page.getByRole('button', { name: words('list.undo') }).click();
    await expect(chip(`${name} 2`)).toHaveAttribute('aria-pressed', 'true');
  });

  test('runs an action on many rows and says what was refused', async ({ page, words, lang }) => {
    // Each language has its own rows, because both run at the same time.
    const [one, delivered] = lang === 'ar' ? ['SH-0001', 'SH-0002'] : ['SH-0004', 'SH-0005'];
    await page.getByRole('searchbox').fill('SH-000');
    await expect(rows(page)).toHaveCount(9);
    const pick = (code: string) => page.getByRole('checkbox', { name: `${words('table.pick')} ${code}` }).check();
    await pick(one);
    await pick(delivered);
    const bar = page.getByRole('region', { name: words('list.picked_name') });
    await expect(bar).toContainText(fill(words('list.picked'), { count: 2 }));
    await expectGoodPage(page, lang);
    await bar.getByRole('button', { name: lang === 'ar' ? 'سلّم' : 'Deliver' }).click();
    const result = page.getByRole('dialog', { name: words('list.result_title') });
    await expect(result).toContainText(fill(words('list.result_text'), { done: 1, others: 1 }));
    await expect(result.getByRole('listitem')).toContainText(delivered);
    await result.getByRole('button', { name: words('dialog.ok') }).click();
    // The refused one stays picked, and the done one has its new state.
    await expect(bar).toContainText(fill(words('list.picked'), { count: 1 }));
    await expect(page.getByRole('row', { name: one })).toContainText(lang === 'ar' ? 'اتسلمت' : 'Delivered');
  });

  test('saves the rows that are on the screen as a file', async ({ page, words }) => {
    await page.getByRole('searchbox').fill('SH-001');
    await expect(rows(page)).toHaveCount(10);
    await page.getByRole('button', { name: words('list.export') }).click();
    const [file] = await Promise.all([page.waitForEvent('download'), page.getByRole('menuitem', { name: words('list.csv') }).click()]);
    expect(file.suggestedFilename()).toMatch(/\.csv$/);
    const lines = readFileSync(await file.path(), 'utf8').trim().split(/\r?\n/);
    expect(lines).toHaveLength(11);
    await expect(page.locator('.toast')).toContainText('.csv');
  });

  test('says why there is no list, and what to do', async ({ page, words, lang }) => {
    const info = '**/api/app/lists/test_parcels';
    const parcels = /\/api\/app\/test-parcels/;
    await page.route(info, (route) => route.fulfill({ status: 403, json: { code: 'denied', title: 'no', status: 403 } }));
    await page.reload();
    await expect(page.getByText(words('list.denied'))).toBeVisible();
    await expect(page.getByRole('button', { name: words('state.retry') })).toHaveCount(0);
    await page.unroute(info);

    await page.route(parcels, (route) => route.abort());
    await page.reload();
    const retry = page.getByRole('button', { name: words('state.retry') });
    await expect(page.getByRole('heading', { name: words('state.offline_title') })).toBeVisible();
    await page.unroute(parcels);
    await page.route(parcels, (route) => route.fulfill({ status: 500, json: { code: 'unexpected', title: 'A fault', status: 500 } }));
    await retry.click();
    await expect(page.getByRole('heading', { name: words('list.error_title') })).toBeVisible();
    await page.unroute(parcels);
    await page.route(parcels, (route) => route.fulfill({ json: [], headers: { 'X-Total-Count': '0' } }));
    await retry.click();
    await expect(page.getByRole('heading', { name: 'No parcels yet' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Add the first parcel' })).toBeVisible();
    await expectGoodPage(page, lang);
  });

  test('is good on a phone, with the filters from the bottom', async ({ page, words, lang }) => {
    await page.setViewportSize({ width: 360, height: 740 });
    // The first column stays in its place, but never over the bar at the bottom.
    await rows(page).nth(20).scrollIntoViewIfNeeded();
    const bar = page.getByRole('navigation', { name: words('shell.bar') });
    const covered = await bar.evaluate((e) => {
      const { left, right, top, bottom } = e.getBoundingClientRect();
      return Array.from({ length: 30 }, (_, i) => document.elementFromPoint(left + ((right - left) * (i + 0.5)) / 30, (top + bottom) / 2)).filter((found) => !e.contains(found)).length;
    });
    expect(covered).toBe(0);
    await page.getByRole('button', { name: words('list.more_filters') }).click();
    const box = await page.getByRole('dialog', { name: words('list.filters') }).boundingBox();
    expect(box?.width).toBe(360);
    expect((box?.y ?? 0) + (box?.height ?? 0)).toBe(740);
    await expectGoodPage(page, lang);
  });

  test('another company never shows the rows of the first', async ({ page, lang }) => {
    // The test person has one company, so the second one is played here.
    await page.route('**/api/me/companies', async (route) => {
      const own = (await (await route.fetch()).json()) as Record<string, unknown>[];
      await route.fulfill({ json: [...own, { ...own[0], code: 'second', name: { ar: 'التانية', en: 'Second' } }] });
    });
    const tenants: string[] = [];
    await page.route(/\/api\/app\/test-parcels/, async (route) => {
      const tenant = (await route.request().headerValue('x-tenant')) ?? '';
      tenants.push(tenant);
      await (tenant === 'second' ? route.fulfill({ json: [], headers: { 'X-Total-Count': '0' } }) : route.continue());
    });
    await page.route('**/api/app/lists/test_parcels', async (route) => route.fulfill({ json: await (await route.fetch({ headers: { ...route.request().headers(), 'x-tenant': 'volt' } })).json() }));
    await page.reload();
    await expect(rows(page)).toHaveCount(50);
    await page.evaluate(() => {
      history.pushState(null, '', '/c/second/parts');
      dispatchEvent(new PopStateEvent('popstate'));
    });
    await expect(page.getByRole('heading', { name: 'No parcels yet' })).toBeVisible();
    await expect(rows(page)).toHaveCount(0);
    expect(tenants.at(-1)).toBe('second');
    await expect(page.locator('html')).toHaveAttribute('lang', lang);
  });
});
