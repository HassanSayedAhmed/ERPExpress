import { writeFile } from 'node:fs/promises';
import { Page, admin, adminSession, codeOf, dashboard, expect, expectGoodPage, ownerSession, signIn, test, userOf } from './test';

/** Only the cookie: each run has its own language. */
async function keep(page: Page, file: string): Promise<void> {
  const { cookies } = await page.context().storageState();
  await writeFile(file, JSON.stringify({ cookies, origins: [] }));
}

test('the platform admin gives the second factor', async ({ page, words, lang }) => {
  await signIn(page, words, admin, 'platform');
  await expect(page.getByRole('heading', { name: words('second.title') })).toBeVisible();
  await expectGoodPage(page, lang);

  await page.getByLabel(words('second.code')).fill(codeOf(userOf('platform').SecondFactor ?? ''));
  await page.getByRole('button', { name: words('second.confirm') }).click();
  await expect(page).toHaveURL(`${admin}/home`);
  await keep(page, adminSession);
});

test('the owner of a company signs in', async ({ page, words }) => {
  await signIn(page, words, dashboard, 'volt');
  await expect(page).toHaveURL(`${dashboard}/c/volt/home`);
  await keep(page, ownerSession);
});
