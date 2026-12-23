import { admin, adminSession, dashboard, expect, expectGoodPage, signIn, test } from '../kit/test';

test.describe('the company dashboard', () => {
  test.beforeEach(async ({ page, words }) => {
    await signIn(page, words, dashboard, 'volt');
    await expect(page).toHaveURL(`${dashboard}/c/volt/home`);
  });

  test('the menu opens one group at a time', async ({ page, words, lang }) => {
    const menu = page.getByRole('navigation', { name: words('shell.menu') });
    await expect(menu.getByRole('link')).toHaveCount(7);
    await menu.getByRole('link', { name: words('nav.sales.name') }).click();
    await menu.getByRole('link', { name: words('nav.sales.orders') }).click();
    await expect(page).toHaveURL(`${dashboard}/c/volt/sales/orders`);
    await expect(page.getByRole('heading', { name: words('nav.sales.orders') })).toBeVisible();
    await menu.getByRole('link', { name: words('nav.stock.name') }).click();
    await expect(menu.getByRole('link', { name: words('nav.sales.quotes') })).toHaveCount(0);
    await expectGoodPage(page, lang);
  });

  test('the language changes at once and stays after a reload', async ({ page, lang }) => {
    const other = lang === 'ar' ? 'en' : 'ar';
    await page.locator('erp-account-menu button').click();
    await page.getByRole('menuitemradio', { name: other === 'en' ? 'English' : 'العربية' }).click();
    await expectGoodPage(page, other);
    await page.reload();
    await expect(page.locator('html')).toHaveAttribute('lang', other);
  });

  test('another company does not open, on the screen or in the API', async ({ page, words }) => {
    await page.goto(`${dashboard}/c/stylecorner/home`);
    await expect(page.getByRole('heading', { name: words('not_yours.title') })).toBeVisible();
    const status = async (company: string) => (await page.request.get(`${dashboard}/api/app/approvals`, { headers: { 'X-Tenant': company } })).status();
    expect(await status('stylecorner')).toBe(await status('no-such-company'));
  });

  test('sign-out ends the session', async ({ page, words }) => {
    await page.locator('erp-account-menu button').click();
    await page.getByRole('menuitem', { name: words('shell.sign_out') }).click();
    await expect(page).toHaveURL(`${dashboard}/sign-in`);
    expect((await page.request.get(`${dashboard}/api/me/companies`)).status()).toBe(401);
    await page.goto(`${dashboard}/c/volt/home`);
    await expect(page).toHaveURL(/sign-in/);
  });

  test('a phone gets the bottom bar and «المزيد»', async ({ page, words, lang }) => {
    await page.setViewportSize({ width: 360, height: 740 });
    const bar = page.getByRole('navigation', { name: words('shell.bar') });
    await expect(bar.getByRole('link')).toHaveCount(5);
    await bar.getByRole('link', { name: words('nav.more') }).click();
    await page.getByRole('link', { name: words('nav.delivery.name') }).click();
    await expect(page).toHaveURL(`${dashboard}/c/volt/delivery`);
    await expectGoodPage(page, lang);
  });
});

test.describe('the administration', () => {
  test.use({ storageState: adminSession });

  test('shows its menu and its note', async ({ page, words, lang }) => {
    await page.goto(admin);
    await expect(page.getByRole('note')).toHaveText(words('shell.admin_note'));
    await page.getByRole('link', { name: words('nav.companies.name') }).click();
    await expect(page).toHaveURL(`${admin}/companies`);
    await expectGoodPage(page, lang);
  });

  test('asks for a computer on a phone', async ({ page, words, lang }) => {
    await page.setViewportSize({ width: 390, height: 844 });
    await page.goto(admin);
    await expect(page.getByRole('heading', { name: words('desktop_only.title') })).toBeVisible();
    await expect(page.getByRole('button', { name: words('desktop_only.copy') })).toBeVisible();
    await expectGoodPage(page, lang);
  });
});
