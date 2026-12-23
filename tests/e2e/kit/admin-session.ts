import { writeFile } from 'node:fs/promises';
import { admin, adminSession, codeOf, expect, expectGoodPage, signIn, test, userOf } from './test';

test('the platform admin gives the second factor', async ({ page, words, lang }) => {
  await signIn(page, words, admin, 'platform');
  await expect(page.getByRole('heading', { name: words('second.title') })).toBeVisible();
  await expectGoodPage(page, lang);

  await page.getByLabel(words('second.code')).fill(codeOf(userOf('platform').SecondFactor ?? ''));
  await page.getByRole('button', { name: words('second.confirm') }).click();
  await expect(page).toHaveURL(`${admin}/home`);
  // Only the cookie: each run has its own language.
  const { cookies } = await page.context().storageState();
  await writeFile(adminSession, JSON.stringify({ cookies, origins: [] }));
});
