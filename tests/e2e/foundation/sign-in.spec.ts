import { admin, dashboard, expect, expectGoodPage, signIn, test, userOf } from '../kit/test';

test('the owner signs in with an email and lands in the only company', async ({ page, words, lang }) => {
  await page.goto(`${dashboard}/`);
  await expect(page).toHaveURL(`${dashboard}/sign-in`);
  await expect(page.getByRole('heading', { name: words('sign_in.title') })).toBeVisible();
  await expectGoodPage(page, lang);

  await signIn(page, words, dashboard, 'volt');
  await expect(page).toHaveURL(`${dashboard}/c/volt/home`);
});

test('a page that needs a session opens again after sign-in', async ({ page, words }) => {
  await signIn(page, words, `${dashboard}/c/volt/sales/orders`, 'volt');
  await expect(page).toHaveURL(`${dashboard}/c/volt/sales/orders`);
});

test('an address of another site is not opened after sign-in', async ({ page, words }) => {
  await signIn(page, words, `${dashboard}/sign-in?back=//example.test/c/volt`, 'volt');
  await expect(page).toHaveURL(`${dashboard}/c/volt/home`);
});

test('a wrong password and an unknown account get the same answer', async ({ page, words, lang }) => {
  const answers: string[] = [];
  for (const login of [`nobody-${lang}@volt.test`, userOf('stylecorner').Login]) {
    await page.goto(`${dashboard}/sign-in`);
    await page.getByRole('tab', { name: words('sign_in.email') }).click();
    await page.getByRole('textbox', { name: words('sign_in.email') }).fill(login);
    await page.getByLabel(words('sign_in.password')).fill('not the password');
    await page.getByRole('button', { name: words('sign_in.enter') }).click();
    answers.push(await page.getByRole('alert').innerText());
  }

  expect(answers[0]).toBe(answers[1]);
  await expectGoodPage(page, lang);
});

test('without a connection the page says so', async ({ page, words }) => {
  await page.goto(`${dashboard}/sign-in`);
  await page.route('**/api/**', (route) => route.abort());
  await page.getByRole('textbox', { name: words('sign_in.phone') }).fill('01012345678');
  await page.getByLabel(words('sign_in.password')).fill('some password');
  await page.getByRole('button', { name: words('sign_in.enter') }).click();
  await expect(page.getByRole('alert')).toHaveText(words('state.offline_text'));
});

// The server side of these two is in Access.IntegrationTests. No route makes an invitation until stage 3.
test('a new admin scans the key of the second factor', async ({ page, words, lang }) => {
  await page.route('**/api/auth/sign-in', (route) => route.fulfill({ json: { next: 'set_second_factor', key: null } }));
  await page.route('**/api/auth/second-factor/setup', (route) =>
    route.fulfill({ json: { secret: 'JBSWY3DPEHPK3PXPJBSWY3DPEHPK3PXP', uri: 'otpauth://totp/ERP:x?secret=JBSWY3DPEHPK3PXPJBSWY3DPEHPK3PXP' } }),
  );
  await signIn(page, words, admin, 'platform');
  await expect(page.getByRole('img', { name: words('second.qr') })).toBeVisible();
  await expect(page.getByText('JBSW Y3DP EHPK 3PXP JBSW Y3DP EHPK 3PXP')).toBeVisible();
  await expectGoodPage(page, lang);
});

test('an invitation: a short password, then a good one', async ({ page, words, lang }) => {
  await page.route('**/api/invitations/abc/accept', (route) =>
    (route.request().postDataJSON() as { password: string }).password.length < 10
      ? route.fulfill({ status: 422, json: { code: 'not_valid', title: 'x', status: 422, fields: { password: 'min_length:10' } } })
      : route.fulfill({ status: 204 }),
  );
  await page.goto(`${admin}/invitations/abc`);
  const send = async (password: string) => {
    await page.getByLabel(words('invitation.password'), { exact: true }).fill(password);
    await page.getByLabel(words('new_password.repeat')).fill(password);
    await page.getByRole('button', { name: words('invitation.save') }).click();
  };
  await send('short');
  await expect(page.getByText(words('new_password.too_short').replace('{{length}}', '10'))).toBeVisible();
  await expectGoodPage(page, lang);
  await send('a much longer one');
  await expect(page.getByText(words('invitation.done'))).toBeVisible();
});

test('the server does not know an invitation', async ({ page, words }) => {
  await page.goto(`${admin}/invitations/not-a-real-code`);
  await page.getByLabel(words('invitation.password'), { exact: true }).fill('a much longer one');
  await page.getByLabel(words('new_password.repeat')).fill('a much longer one');
  await page.getByRole('button', { name: words('invitation.save') }).click();
  await expect(page.getByRole('alert')).toBeVisible();
});
