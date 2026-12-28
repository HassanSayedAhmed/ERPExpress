import { Page, dashboard, expect, expectGoodPage, ownerSession, test } from '../kit/test';

const address = '**/api/app/test-note';
const minutesAgo = (minutes: number) => new Date(Date.now() - minutes * 60_000 - 5000).toISOString();

/** Sara saved the same note before this person. The server refuses the version that this person read first. */
async function serve(page: Page, { by = 'سارة' as string | null, minutes = 2, now = 'After 6 pm' } = {}) {
  const sent: { note: string; version: string }[] = [];
  await page.route(address, (route) => {
    if (route.request().method() === 'GET') {
      return route.fulfill({ json: { note: now, version: 'second' } });
    }

    const body = route.request().postDataJSON() as { note: string; version: string };
    sent.push(body);
    return body.version === 'second'
      ? route.fulfill({ json: {} })
      : route.fulfill({
          status: 409,
          json: { code: 'changed_by_other', title: 'Someone else changed this before you', status: 409, changedBy: by, changedAt: minutesAgo(minutes) },
        });
  });
  await page.goto(`${dashboard}/c/volt/parts`);
  await page.getByRole('textbox', { name: 'Note' }).fill('Before noon');
  await page.getByRole('button', { name: 'Save the note' }).click();
  return sent;
}

const area = (page: Page) => page.getByRole('region', { name: 'Saving' });

test.use({ storageState: ownerSession });

test.describe('two people save the same record (quickstart 21)', () => {
  test('the second sees who and when, and saves after seeing both', async ({ page, words, lang }) => {
    const sent = await serve(page);
    const alert = area(page).getByRole('alert');
    await expect(alert).toContainText(lang === 'ar' ? /اتعدّل من «.?سارة.?» من دقيقتين/ : /Changed by «.?سارة.?» 2 minutes ago/);
    await expect(alert).toContainText(words('saved_first.not_yet'));
    await expect(page.getByRole('textbox', { name: 'Note' })).toHaveValue('Before noon');
    await expectGoodPage(page, lang);

    const opener = alert.getByRole('button', { name: words('saved_first.show') });
    const dialog = page.getByRole('dialog', { name: words('saved_first.title') });
    await opener.click();
    await expect(dialog).toContainText('After 6 pm');
    await expect(dialog).toContainText('Before noon');
    await expectGoodPage(page, lang);
    // Closing it changes nothing.
    await page.keyboard.press('Escape');
    await expect(dialog).toBeHidden();
    await expect(opener).toBeFocused();
    expect(sent).toHaveLength(1);

    await opener.click();
    await dialog.getByRole('button', { name: words('saved_first.keep_yours') }).click();
    await expect(page.getByTestId('saved')).toHaveText('saved: Before noon');
    await expect(alert).toBeHidden();
    expect(sent.map((s) => s.version)).toEqual(['first', 'second']);
  });

  test('can take what is saved, on a phone', async ({ page, words, lang }) => {
    await page.setViewportSize({ width: 360, height: 740 });
    const sent = await serve(page, { by: null, minutes: 3 * 24 * 60 });
    const alert = area(page).getByRole('alert');
    // Without a name, and after a day the date says more than the days.
    await expect(alert).toContainText(words('saved_first.by_someone').split('{{')[0]);
    await expect(alert).toContainText('·');
    await alert.getByRole('button', { name: words('saved_first.show') }).click();
    const dialog = page.getByRole('dialog', { name: words('saved_first.title') });
    await expect(dialog).toBeVisible();
    await expectGoodPage(page, lang);
    await dialog.getByRole('button', { name: words('saved_first.take_saved') }).click();
    await expect(page.getByRole('textbox', { name: 'Note' })).toHaveValue('After 6 pm');
    await expect(alert).toBeHidden();
    expect(sent).toHaveLength(1);
  });

  test('says when both are the same, and when the record cannot be read', async ({ page, words }) => {
    await serve(page, { now: 'Before noon' });
    const show = area(page).getByRole('button', { name: words('saved_first.show') });
    const dialog = page.getByRole('dialog', { name: words('saved_first.title') });
    await show.click();
    await expect(dialog).toContainText(words('saved_first.same'));
    await expect(dialog.getByRole('button', { name: words('saved_first.keep_yours') })).toBeHidden();
    await page.keyboard.press('Escape');
    await page.unroute(address);
    await page.route(address, (route) => route.abort());
    await show.click();
    await expect(area(page).getByRole('alert')).toContainText(words('state.offline_text'));
    await expect(dialog).toBeHidden();
  });
});
