import { Page, dashboard, expect, expectGoodPage, ownerSession, test } from '../kit/test';

const values = async (page: Page): Promise<Record<string, unknown>> => JSON.parse(await page.getByTestId('values').innerText()) as Record<string, unknown>;

test.describe('the shared parts', () => {
  test.use({ storageState: ownerSession });

  test.beforeEach(async ({ page }) => {
    await page.goto(`${dashboard}/c/volt/parts`);
    await expect(page.getByRole('row')).toHaveCount(51);
  });

  test('are good on a computer and on a phone', async ({ page, lang }) => {
    await expectGoodPage(page, lang);
    await page.setViewportSize({ width: 360, height: 740 });
    await expectGoodPage(page, lang);
  });

  test('a day can be typed, also with Arabic digits, and a wrong one is said', async ({ page, words, lang }) => {
    const day = page.getByRole('textbox', { name: 'Day', exact: true });
    await day.fill('1/12/2026');
    await day.blur();
    await expect(day).toHaveValue(lang === 'ar' ? '1 ديسمبر 2026' : '1 December 2026');
    await day.fill('٣-١-٢٧');
    await day.blur();
    expect((await values(page))['day']).toBe('2027-01-03');
    await day.fill('31/2/2026');
    await day.blur();
    await expect(page.getByRole('alert').filter({ hasText: words('date.wrong') })).toBeVisible();
    await expect(day).toHaveValue('31/2/2026');
    expect((await values(page))['day']).toBe('');

    const december = page.getByRole('textbox', { name: 'Day in December' });
    await december.fill('1/12/2026');
    await december.blur();
    await expect(page.getByRole('alert').filter({ hasText: words('date.outside') })).toBeVisible();
  });

  test('the calendar works with the keyboard and gives the focus back', async ({ page, words, lang }) => {
    const day = page.getByRole('textbox', { name: 'Day', exact: true });
    await day.fill('10/12/2026');
    await day.blur();
    const opener = page.getByRole('button', { name: `${words('date.pick')} · Day`, exact: true });
    await opener.press('Enter');
    const calendar = page.getByRole('dialog', { name: 'Day', exact: true });
    await expect(calendar.locator('[data-day="2026-12-10"]')).toBeFocused();
    // The week starts on Saturday.
    await expect(calendar.getByRole('columnheader').first()).toHaveAttribute('aria-label', lang === 'ar' ? 'السبت' : 'Saturday');
    // The arrow that points to the next day follows the direction of the page.
    await page.keyboard.press(lang === 'ar' ? 'ArrowLeft' : 'ArrowRight');
    await expect(calendar.locator('[data-day="2026-12-11"]')).toBeFocused();
    await page.keyboard.press('ArrowDown');
    await page.keyboard.press('PageDown');
    await expect(calendar.locator('[data-day="2027-01-18"]')).toBeFocused();
    await expectGoodPage(page, lang);
    await page.keyboard.press('Enter');
    await expect(calendar).toBeHidden();
    await expect(opener).toBeFocused();
    expect((await values(page))['day']).toBe('2027-01-18');
    await opener.press('Enter');
    await page.keyboard.press('Escape');
    await expect(calendar).toBeHidden();
    await expect(opener).toBeFocused();
  });

  test('choices, boxes and switches keep their value', async ({ page }) => {
    await page.getByRole('combobox', { name: 'Select' }).selectOption({ label: 'Second' });
    const chips = page.getByRole('group', { name: 'Chips' });
    await chips.getByRole('button', { name: 'First' }).click();
    await chips.getByRole('button', { name: 'Second' }).click();
    await chips.getByRole('button', { name: 'First' }).click();
    await page.getByRole('switch', { name: 'Switch' }).check();
    await expect(page.getByRole('checkbox', { name: 'Box' })).toBeChecked();
    expect(await values(page)).toMatchObject({ one: 'b', many: ['b'], yes: true });
  });

  test('a toast says what happened and goes away', async ({ page, lang }) => {
    await page.getByRole('button', { name: 'Toast' }).click();
    const toast = page.locator('.toast', { hasText: 'Saved' });
    await expect(toast).toBeVisible();
    await expectGoodPage(page, lang);
    await page.mouse.move(0, 0);
    await expect(toast).toBeHidden({ timeout: 8000 });
  });
});
