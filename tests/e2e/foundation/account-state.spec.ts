import { Page, dashboard, expect, expectGoodPage, ownerSession, test } from '../kit/test';

test.use({ storageState: ownerSession });

/** No screen can change the status yet (T059), so the answer of the server is changed here. */
async function become(page: Page, change: Record<string, unknown>, more: Record<string, unknown>[] = []): Promise<void> {
  await page.unroute('**/api/me/companies');
  await page.route('**/api/me/companies', async (route) => {
    const [own] = (await (await route.fetch()).json()) as Record<string, unknown>[];
    expect(own).toMatchObject({ status: 'active', statusReason: null });
    await route.fulfill({ json: [{ ...own, ...change }, ...more.map((m) => ({ ...own, ...m }))] });
  });
}

test('an active account has no banner and no gap in its place', async ({ page }) => {
  await page.goto(`${dashboard}/c/volt/home`);
  await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
  await expect(page.locator('.banners')).toBeHidden();
});

test('an account under review says so on every page, and why to the owner', async ({ page, words, lang }) => {
  await become(page, { status: 'under_review', statusReason: 'case 92' });
  await page.goto(`${dashboard}/c/volt/home`);
  const banner = page.getByRole('status').filter({ hasText: words('account.under_review.title') });
  await expect(banner).toContainText(words('account.under_review.text'));
  await expect(banner.getByText('case 92')).toBeHidden();
  await banner.getByText(words('account.why')).click();
  await expect(banner.getByText('case 92')).toBeVisible();
  await expectGoodPage(page, lang);
  await page.setViewportSize({ width: 360, height: 740 });
  await expectGoodPage(page, lang);
  await page.goto(`${dashboard}/c/volt/more`);
  await expect(banner).toBeVisible();

  // For everyone else the server sends no reason.
  await become(page, { status: 'under_review', statusReason: null });
  await page.reload();
  await expect(banner).toBeVisible();
  await expect(page.getByText(words('account.why'))).toHaveCount(0);
});

for (const status of ['preparing', 'paused_by_tenant', 'closed']) {
  test(`an account that is ${status} says what it means`, async ({ page, words, lang }) => {
    await become(page, { status });
    await page.goto(`${dashboard}/c/volt/home`);
    const banner = page.getByRole('status').filter({ hasText: words(`account.${status}.title`) });
    await expect(banner).toContainText(words(`account.${status}.text`));
    await expectGoodPage(page, lang);
  });
}

test('the choice of the company shows the state beside the name', async ({ page, words, lang }) => {
  await become(page, {}, [{ code: 'second', name: { ar: 'التانية', en: 'Second' }, status: 'under_review' }]);
  await page.goto(`${dashboard}/companies`);
  await expect(page.getByRole('link').filter({ hasText: lang === 'ar' ? 'التانية' : 'Second' })).toContainText(words('account.under_review.name'));
  await expect(page.getByText(words('account.under_review.name'))).toHaveCount(1);
  await expectGoodPage(page, lang);
});
