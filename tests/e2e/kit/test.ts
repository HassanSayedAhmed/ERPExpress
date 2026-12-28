import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import AxeBuilder from '@axe-core/playwright';
import { Page, expect, test as base } from '@playwright/test';
import { TOTP } from 'otpauth';
import { set } from '../playwright.config';

export { expect, type Page, type Route } from '@playwright/test';
export { admin, adminSession, dashboard, ownerSession } from '../playwright.config';

type Lang = 'ar' | 'en';
interface TestUser {
  Company: string;
  Login: string;
  Password: string;
  SecondFactor: string | null;
}
type Tree = { [key: string]: string | Tree };

const root = join(__dirname, '..', '..', '..');
const read = (path: string): unknown => JSON.parse(readFileSync(join(root, path), 'utf8'));

/** The words of the screen in the language of the run, from the same file that the apps load. */
export type Words = (key: string) => string;

export const test = base.extend<{ lang: Lang; words: Words; look: void }>({
  lang: async ({}, use, info) => use(info.project.metadata['lang'] as Lang),
  words: async ({ lang }, use) => {
    const file = read(`web/projects/shared/texts/files/${lang}.json`) as Tree;
    await use((key) => {
      const found = key.split('.').reduce<string | Tree | undefined>((tree, part) => (typeof tree === 'object' ? tree[part] : undefined), file);
      if (typeof found !== 'string') {
        throw new Error(`${key} is not in the texts.`);
      }

      return found;
    });
  },
  look: [
    async ({ page, lang }, use) => {
      await page.addInitScript((value) => localStorage.getItem('erp.lang') ?? localStorage.setItem('erp.lang', value), lang);
      await use();
    },
    { auto: true },
  ],
});

export function userOf(company: string): TestUser {
  const user = (read(`.local/${set}/test-users.json`) as TestUser[]).find((u) => u.Company === company);
  if (!user) {
    throw new Error(`There is no test user for ${company}.`);
  }

  return user;
}

export async function signIn(page: Page, words: Words, app: string, company: string): Promise<void> {
  const user = userOf(company);
  await page.goto(app);
  await page.getByRole('tab', { name: words('sign_in.email') }).click();
  await page.getByRole('textbox', { name: words('sign_in.email') }).fill(user.Login);
  await page.getByLabel(words('sign_in.password')).fill(user.Password);
  await page.getByRole('button', { name: words('sign_in.enter') }).click();
}

/** The code that the authenticator app of this user shows now. */
export function codeOf(secret: string): string {
  return new TOTP({ secret }).generate();
}

/** The page has the direction of its language, nothing is wider than the window, and the accessibility rules pass. */
export async function expectGoodPage(page: Page, lang: Lang): Promise<void> {
  await expect(page.locator('html')).toHaveAttribute('dir', lang === 'ar' ? 'rtl' : 'ltr');
  await expect(page.locator('html')).toHaveAttribute('lang', lang);
  expect(await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth)).toBe(0);
  expect((await new AxeBuilder({ page }).withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']).analyze()).violations.map((v) => `${v.id}: ${v.nodes[0]?.html}`)).toEqual([]);
}
