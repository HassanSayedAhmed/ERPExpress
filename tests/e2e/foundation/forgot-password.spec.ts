import { Page } from '@playwright/test';
import { Words, admin, dashboard, expect, expectGoodPage, test } from '../kit/test';

async function askForCode(page: Page, words: Words, login: string): Promise<void> {
  await page.getByLabel(words('forgot.login')).fill(login);
  await page.getByRole('button', { name: words('forgot.send') }).click();
  await expect(page.getByRole('heading', { name: words('forgot.new_title') })).toBeVisible();
}

async function save(page: Page, words: Words, code: string, password: string): Promise<void> {
  await page.getByLabel(words('forgot.code'), { exact: true }).fill(code);
  await page.getByLabel(words('forgot.password'), { exact: true }).fill(password);
  await page.getByLabel(words('new_password.repeat')).fill(password);
  await page.getByRole('button', { name: words('forgot.save'), exact: true }).click();
}

for (const [name, app] of Object.entries({ admin, dashboard })) {
  // The real server. An unknown account goes the same way as a known one, and the page never says which it is.
  test(`${name}: from sign-in to a code that is not right`, async ({ page, words, lang }) => {
    await page.goto(`${app}/sign-in`);
    await page.getByRole('link', { name: words('forgot.title') }).click();
    await expect(page).toHaveURL(`${app}/forgot-password`);
    await expect(page.getByText(words('forgot.no_email'))).toBeVisible();
    await expectGoodPage(page, lang);

    await askForCode(page, words, `nobody-${name}-${lang}@volt.test`);
    await expect(page.getByText(words('forgot.no_email'))).toBeVisible();
    await expectGoodPage(page, lang);

    const answer = page.waitForResponse('**/api/auth/reset-password');
    await save(page, words, '000000', 'a much longer one');
    expect((await answer).status()).toBe(410);
    await expect(page.getByRole('alert')).toBeVisible();
    await expect(page.getByLabel(words('forgot.code'), { exact: true })).toHaveValue('000000');
    // Nothing about the person or the code is in the address.
    await expect(page).toHaveURL(`${app}/forgot-password`);
    await expectGoodPage(page, lang);

    await page.getByRole('link', { name: words('forgot.back') }).click();
    await expect(page).toHaveURL(`${app}/sign-in`);
  });
}

// The code is in an email, and Access.IntegrationTests reads it there. Here the server is played.
test('a short password, then a good one', async ({ page, words, lang }) => {
  await page.route('**/api/auth/forgot-password', (route) => route.fulfill({ status: 202 }));
  const sent: unknown[] = [];
  await page.route('**/api/auth/reset-password', (route) => {
    const body = route.request().postDataJSON() as { password: string };
    sent.push(body);
    return body.password.length < 10
      ? route.fulfill({ status: 422, json: { code: 'not_valid', title: 'x', status: 422, fields: { password: 'min_length:10' } } })
      : route.fulfill({ status: 204 });
  });
  await page.goto(`${dashboard}/forgot-password`);
  await askForCode(page, words, ' 01012345678 ');
  await save(page, words, '482913', 'short');
  await expect(page.getByText(words('new_password.too_short').replace('{{length}}', '10'))).toBeVisible();

  await page.getByLabel(words('new_password.repeat')).fill('other');
  await expect(page.getByText(words('new_password.differs'))).toBeVisible();
  await expect(page.getByRole('button', { name: words('forgot.save'), exact: true })).toBeDisabled();

  await save(page, words, '482913', 'a much longer one');
  await expect(page.getByText(words('forgot.done'))).toBeVisible();
  await expectGoodPage(page, lang);
  expect(sent.at(-1)).toEqual({ login: '01012345678', code: '482913', password: 'a much longer one' });
  await page.getByRole('link', { name: words('sign_in.enter') }).click();
  await expect(page).toHaveURL(`${dashboard}/sign-in`);
});

test('a new code can be asked for after a minute', async ({ page, words }) => {
  let asked = 0;
  await page.route('**/api/auth/forgot-password', (route) => {
    asked++;
    return route.fulfill({ status: 202 });
  });
  await page.clock.install();
  await page.goto(`${dashboard}/forgot-password`);
  await askForCode(page, words, 'mona@volt.test');
  const again = page.getByRole('button', { name: words('forgot.again') });
  await expect(page.getByRole('timer')).toBeVisible();
  await expect(again).toBeHidden();

  await page.clock.runFor(61_000);
  await page.getByLabel(words('forgot.code'), { exact: true }).fill('482913');
  await again.click();
  await expect(page.getByRole('timer')).toBeVisible();
  await expect(page.getByLabel(words('forgot.code'), { exact: true })).toHaveValue('');
  expect(asked).toBe(2);
});

test('a locked sign-in shows the way out', async ({ page, words, lang }) => {
  await page.route('**/api/auth/sign-in', (route) => route.fulfill({ status: 429, json: { code: 'too_many_tries', title: 'x', status: 429 } }));
  await page.goto(`${dashboard}/sign-in`);
  await page.getByRole('textbox', { name: words('sign_in.phone') }).fill('01012345678');
  await page.getByLabel(words('sign_in.password')).fill('some password');
  await page.getByRole('button', { name: words('sign_in.enter') }).click();
  await expect(page.getByRole('alert')).toContainText(words('sign_in.locked'));
  await expectGoodPage(page, lang);
});
