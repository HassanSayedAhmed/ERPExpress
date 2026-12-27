import { Page, Route, dashboard, expect, expectGoodPage, ownerSession, test } from '../kit/test';

const work = '**/api/app/test-confirm';
const answer = (page: Page) => page.getByTestId('answer');

test.use({ storageState: ownerSession });

test.beforeEach(async ({ page }) => {
  await page.goto(`${dashboard}/c/volt/parts`);
  await expect(page.getByRole('heading', { level: 1, name: 'Shared parts' })).toBeVisible();
});

test.describe('the top of a page', () => {
  test('says what the page is, and «?» gives an example and the focus back', async ({ page, words, lang }) => {
    await expect(page.getByText('Every part of the screens in one place')).toBeVisible();
    const opener = page.getByRole('button', { name: words('page.what') });
    const help = page.getByRole('dialog', { name: 'Shared parts' });
    await opener.press('Enter');
    await expect(help).toBeFocused();
    await expect(help).toContainText(words('help.example').replace('{{text}}', 'the same date field'));
    await expect(opener).toHaveAttribute('aria-expanded', 'true');
    await expectGoodPage(page, lang);
    await page.keyboard.press('Escape');
    await expect(help).toBeHidden();
    await expect(opener).toBeFocused();
    await opener.press('Enter');
    await expect(help).toBeFocused();
    await page.keyboard.press('Tab');
    await expect(help).toBeHidden();
    await expect(opener).toBeFocused();
    // The same button closes it, and so does a click anywhere else.
    await opener.click();
    await expect(help).toBeVisible();
    await opener.click();
    await expect(help).toBeHidden();
    await opener.click();
    await page.getByRole('heading', { level: 1 }).click();
    await expect(help).toBeHidden();
  });

  test('fits a phone, and «المزيد» has it too', async ({ page, words, lang }) => {
    await page.setViewportSize({ width: 360, height: 740 });
    await page.getByRole('button', { name: words('page.what') }).click();
    const box = await page.getByRole('dialog', { name: 'Shared parts' }).boundingBox();
    expect(box?.x).toBeGreaterThanOrEqual(0);
    expect((box?.x ?? 0) + (box?.width ?? 0)).toBeLessThanOrEqual(360);
    await page.goto(`${dashboard}/c/volt/more`);
    await expect(page.getByText(words('more.purpose'))).toBeVisible();
    await page.getByRole('button', { name: words('page.what') }).click();
    await expect(page.getByText(words('more.help'))).toBeVisible();
    await expectGoodPage(page, lang);
  });
});

test.describe('the question before a step that costs money or cannot come back', () => {
  test('shows the amounts and starts on the safe button', async ({ page, words, lang }) => {
    let calls = 0;
    await page.route(work, (route) => (calls++, route.fulfill({ json: {} })));
    const ask = page.getByRole('button', { name: 'Ask to pay' });
    const question = page.getByRole('dialog', { name: 'Show the customer data?' });
    await ask.click();
    await expect(question.getByRole('button', { name: 'No, wait for the customer' })).toBeFocused();
    await expect(question).toContainText(lang === 'ar' ? '1,225 ج.م' : 'EGP 1,225');
    await expect(question).toContainText('This cannot be undone');
    await expectGoodPage(page, lang);
    // Every way out is a no.
    await page.keyboard.press('Enter');
    await expect(question).toBeHidden();
    await expect(answer(page)).toHaveText('not done');
    await expect(ask).toBeFocused();
    await ask.click();
    await page.keyboard.press('Escape');
    await expect(question).toBeHidden();
    await ask.click();
    await question.getByRole('button', { name: words('dialog.close') }).click();
    await expect(question).toBeHidden();
    await ask.click();
    await page.mouse.click(5, 5);
    await expect(question).toBeHidden();
    expect(calls).toBe(0);
    await ask.click();
    await question.getByRole('button', { name: 'Show the data and pay EGP 15' }).click();
    await expect(answer(page)).toHaveText('done');
    expect(calls).toBe(1);
  });

  test('waits for the work, pays once, and shows a refusal', async ({ page, words, lang }) => {
    const waiting: Route[] = [];
    await page.route(work, (route) => void waiting.push(route));
    await page.getByRole('button', { name: 'Ask to delete' }).click();
    const question = page.getByRole('dialog', { name: 'Delete 3 products?' });
    const yes = question.getByRole('button', { name: 'Delete 3 products' });
    await yes.click();
    await expect(yes).toHaveAttribute('aria-busy', 'true');
    await yes.click({ force: true });
    await page.keyboard.press('Escape');
    await page.mouse.click(5, 5);
    await expect(question.getByRole('button', { name: words('dialog.close') })).toBeDisabled();
    await expect(question).toBeVisible();
    expect(waiting).toHaveLength(1);
    await waiting[0].fulfill({ status: 409, json: { code: 'conflict', title: 'One of them is in an open order', status: 409 } });
    await expect(question.getByRole('alert')).toContainText('One of them is in an open order');
    await expectGoodPage(page, lang);
    await yes.click();
    await expect.poll(() => waiting.length).toBe(2);
    await waiting[1].abort();
    await expect(question.getByRole('alert')).toContainText(words('state.offline_text'));
    await page.keyboard.press('Escape');
    await expect(question).toBeHidden();
    await expect(answer(page)).toHaveText('not done');
  });

  test('asks for a reason and sends it', async ({ page, words, lang }) => {
    const sent: unknown[] = [];
    await page.route(work, (route) => (sent.push(route.request().postDataJSON()), route.fulfill({ json: {} })));
    await page.setViewportSize({ width: 360, height: 740 });
    const ask = page.getByRole('button', { name: 'Ask for a reason' });
    const question = page.getByRole('dialog', { name: 'Put this company under review?' });
    await ask.click();
    await expect(question).toContainText(words('confirm.changes'));
    await expect(question).toContainText(words('confirm.logged'));
    // The old state comes first in the direction of the page, also when the words are in the other direction.
    const [was, becomes] = await Promise.all([question.getByText('Active'), question.getByText('Under review', { exact: true })].map((e) => e.boundingBox()));
    expect((was?.x ?? 0) > (becomes?.x ?? 0)).toBe(lang === 'ar');
    const yes = question.getByRole('button', { name: 'Put it under review' });
    const choice = question.getByRole('combobox', { name: words('confirm.reason') });
    await yes.click();
    await expect(question.getByText(words('confirm.pick_one'))).toBeVisible();
    await expect(choice).toBeFocused();
    await expectGoodPage(page, lang);
    // «Other» says nothing alone.
    await choice.selectOption('other');
    await yes.click();
    await expect(question.getByText(words('confirm.write_it'))).toBeVisible();
    const details = question.getByRole('textbox', { name: words('confirm.details') });
    await expect(details).toBeFocused();
    await details.fill('  case 92 ');
    await yes.click();
    await expect(answer(page)).toHaveText('done');
    await ask.click();
    await choice.selectOption('complaints');
    await yes.click();
    await expect(question).toBeHidden();
    expect(sent).toEqual([{ reason: 'case 92' }, { reason: 'Complaints of customers' }]);
  });
});
