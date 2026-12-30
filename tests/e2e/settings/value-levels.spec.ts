import type { Locator } from '@playwright/test';
import { Page, admin, adminSession, expect, expectGoodPage, test, type Words } from '../kit/test';
import { companyOf, save } from './admin';

// Quickstart 7. Quickstart 10, a company screen that follows a change of the admin, is in push.spec.ts.
// «أقصى عدد ملاحظات» can be set at every level. The kit gives both companies 13 by the business type and 14 by the contract.
const key = 'sample.max_notes';
const page1 = `${admin}/settings/catalogue`;

const fill = (text: string, words: Record<string, string>) => text.replace(/{{(\w+)}}/g, (_, name: string) => words[name] ?? '');

/** The drawer of the setting, at one place. */
class Drawer {
  readonly box: Locator;
  constructor(
    private readonly page: Page,
    private readonly words: Words,
  ) {
    this.box = page.getByRole('dialog').first();
  }

  async open(level: string, scope = ''): Promise<void> {
    await this.page.goto(`${page1}?level=${level}${scope && `&scope=${scope}`}&key=${key}`);
    await expect(this.box.locator('[data-now]')).toBeVisible();
  }

  field(label: string): Locator {
    return this.box.getByLabel(this.words(label), { exact: true });
  }

  button(label: string): Locator {
    return this.box.getByRole('button', { name: this.words(label), exact: true });
  }

  async save(reason: string): Promise<void> {
    await expect(this.button('settings.save')).toBeDisabled();
    await this.field('settings.reason').fill(reason);
    await this.button('settings.save').click();
    await expect(this.box.locator('[data-effect]')).toHaveCount(0);
  }

  async isNow(value: string, level: string): Promise<void> {
    const text = fill(this.words('settings.now'), { value, level: this.words(`settings.level.${level}`) });
    await expect(this.box.locator('[data-now]')).toHaveText(text);
    await expect(this.box.locator(`[data-level=${level}]`)).toContainText(this.words('settings.in_force'));
  }

  async level(level: string, value: string): Promise<void> {
    await expect(this.box.locator(`[data-level=${level}] .value`)).toHaveText(value);
  }
}

test.use({ storageState: adminSession });

test.describe.serial('the value of a setting at each level', () => {
  let drawer: Drawer;
  let company = '';
  let market = '';
  let platform = '';

  test.beforeEach(async ({ page, words, lang }) => {
    [market, platform] = lang === 'ar' ? ['eg', '7'] : ['sa', '8'];
    company = await companyOf(page.request, lang === 'ar' ? 'volt' : 'stylecorner');
    drawer = new Drawer(page, words);
  });

  test('the source is right at five levels, and «ارجع للموروث» gives the level above', async ({ page, lang, words }) => {
    await drawer.open('company', company);
    await drawer.isNow('14', 'profile');

    await drawer.open('platform');
    await drawer.field('settings.value_of.platform').fill(platform);
    await drawer.save('قيمة المنصة');
    await drawer.isNow(platform, 'platform');

    await drawer.open('market', market);
    await drawer.isNow(platform, 'platform');
    await drawer.field('settings.value_of.market').fill('9');
    await drawer.save('قيمة السوق');
    await drawer.isNow('9', 'market');

    await drawer.open('company', company);
    await drawer.isNow('14', 'profile');
    await drawer.field('settings.value_of.company').fill('21');
    const after = fill(words('settings.after'), { value: '21', level: words('settings.level.company') });
    await expect(drawer.box.locator('[data-effect]')).toContainText(after);
    await expectGoodPage(page, lang);
    await drawer.save('محتاجين أكتر');
    await drawer.isNow('21', 'company');
    for (const [level, value] of Object.entries({ platform, market: '9', business_type: '13', profile: '14', company: '21' })) {
      await drawer.level(level, value);
    }

    await expect(drawer.box.locator('[data-history] li').first()).toContainText('محتاجين أكتر');
    await expectGoodPage(page, lang);

    await drawer.button('settings.back').click();
    await drawer.save('رجوع');
    await drawer.isNow('14', 'profile');
    await drawer.level('company', '—');
  });

  test('a lock of the market leaves the company only reading', async ({ page, lang, words }) => {
    await drawer.open('market', market);
    await drawer.box.getByRole('checkbox', { name: words('settings.lock') }).check();
    await drawer.save('قفل');
    await expect(drawer.box.locator('[data-level=market]')).toContainText(words('settings.locked'));

    await drawer.open('company', company);
    await drawer.isNow('9', 'market');
    await expect(drawer.box.locator('[data-why]')).toHaveText(fill(words('settings.locked_by'), { level: words('settings.level.market') }));
    await expect(drawer.button('settings.save')).toHaveCount(0);
    await expect(drawer.field('settings.value_of.company')).toHaveCount(0);
    await expectGoodPage(page, lang);

    await drawer.open('market', market);
    await drawer.box.getByRole('checkbox', { name: words('settings.lock') }).uncheck();
    await drawer.save('فك القفل');
    await drawer.open('company', company);
    await drawer.isNow('14', 'profile');
  });

  test('a value outside the range is refused at once, and «من غير حد» is a value', async ({ page, lang, words }) => {
    await drawer.open('company', company);
    await drawer.field('settings.value_of.company').fill('1001');
    await expect(drawer.box.getByRole('alert')).toContainText('1,000');
    await expect(drawer.button('settings.save')).toBeDisabled();
    await expect(drawer.box.locator('[data-effect]')).toHaveCount(0);
    await expectGoodPage(page, lang);

    await drawer.box.getByRole('checkbox', { name: words('settings.unlimited') }).check();
    await drawer.save('من غير حد');
    await drawer.isNow(words('settings.unlimited'), 'company');
    await drawer.button('settings.back').click();
    await drawer.save('رجوع');
  });

  test('a narrower range names the companies outside it, and moves them when the admin says so', async ({ page, lang, words }) => {
    await save(page.request, { op: 'set_value', key, level: 'company', scopeId: company, value: 900 });
    await drawer.open('platform');
    await drawer.field('settings.max').fill('500');
    const effect = drawer.box.locator('[data-effect]');
    await expect(effect.getByRole('group')).toContainText('900');
    await drawer.field('settings.reason').fill('حد أقل');
    await expect(drawer.button('settings.save')).toBeDisabled();
    await expectGoodPage(page, lang);
    await effect.getByRole('radio', { name: words('settings.outside_way.fix') }).check();
    await drawer.button('settings.save').click();
    await expect(effect).toHaveCount(0);

    await drawer.open('company', company);
    await drawer.isNow('500', 'company');
    await drawer.button('settings.back').click();
    await drawer.save('رجوع');
    await drawer.open('platform');
    await drawer.button('settings.range_back').click();
    await drawer.save('رجوع الحدود');
    await expect(drawer.field('settings.max')).toHaveValue('1000');
  });

  test('a planned change waits for its day, and is not called planned after it', async ({ page, browser, lang, words }) => {
    await page.clock.install();
    await drawer.open('company', company);
    await drawer.field('settings.value_of.company').fill('33');
    const day = new Date(Date.now() + 2 * 86_400_000).toISOString().slice(0, 10);
    await drawer.field('settings.from_day').fill(day);
    await drawer.field('settings.from_day').blur();
    await drawer.save('من بعد بكرة');
    await drawer.isNow('14', 'profile');
    const planned = drawer.box.getByRole('heading', { name: words('settings.planned'), exact: true });
    await expect(planned).toBeVisible();
    await expectGoodPage(page, lang);
    await page.clock.fastForward(72 * 3_600_000);
    await expect(planned).toHaveCount(0);

    // The clock is of the whole context, so the real day needs another one.
    const today = await browser.newContext({ storageState: adminSession });
    const other = await today.newPage();
    await other.addInitScript((value) => localStorage.setItem('erp.lang', value), lang);
    const again = new Drawer(other, words);
    await again.open('company', company);
    await again.button('settings.cancel.yes').click();
    const ask = other.getByRole('dialog', { name: words('settings.cancel.title') });
    await ask.getByRole('textbox').fill('مش محتاجين');
    await expectGoodPage(other, lang);
    await ask.getByRole('button', { name: words('settings.cancel.yes') }).click();
    await expect(ask).toHaveCount(0);
    await expect(other.getByRole('heading', { name: words('settings.planned'), exact: true })).toHaveCount(0);
    await today.close();
  });

  test('when another admin was first, their value is shown and what is typed stays', async ({ page, lang, words }) => {
    await drawer.open('company', company);
    await drawer.field('settings.value_of.company').fill('41');
    await drawer.field('settings.reason').fill('أنا');
    await expect(drawer.button('settings.save')).toBeEnabled();
    await save(page.request, { op: 'set_value', key, level: 'company', scopeId: company, value: 40 }, 'حد تاني');
    await drawer.button('settings.save').click();
    await expect(drawer.box.getByRole('alert')).toBeVisible();
    await drawer.isNow('40', 'company');
    await expect(drawer.field('settings.value_of.company')).toHaveValue('41');
    await expectGoodPage(page, lang);

    await expect(drawer.button('settings.save')).toBeEnabled();
    await drawer.button('settings.save').click();
    await drawer.isNow('41', 'company');
    await expect(drawer.box.getByRole('alert')).toHaveCount(0);
    await drawer.button('settings.back').click();
    await drawer.save('رجوع');
  });
});

test.describe('the list of settings', () => {
  test('shows groups, sources and the four fixed rules, and finds in both languages', async ({ page, lang, words }) => {
    await page.goto(`${admin}/home`);
    await page.getByRole('navigation', { name: words('shell.foot') }).getByRole('link', { name: words('nav.settings.name') }).click();
    await expect(page).toHaveURL(page1);
    await expect(page.getByRole('heading', { name: words('settings.title'), level: 1 })).toBeVisible();
    await expect(page.locator('.fixed li')).toHaveCount(4);
    await expectGoodPage(page, lang);

    const search = page.getByRole('searchbox', { name: words('settings.search') });
    for (const text of ['ملاحظات', 'most notes']) {
      await search.fill(text);
      await expect(page.locator('tbody').getByRole('button', { name: lang === 'ar' ? 'أقصى عدد ملاحظات' : 'Most notes' })).toBeVisible();
      await expect(page.locator('.fixed')).toHaveCount(0);
    }

    await search.fill('مفيش كده');
    await expect(page.getByText(fill(words('settings.none_named'), { text: 'مفيش كده' }))).toBeVisible();
    await expectGoodPage(page, lang);
    await page.getByRole('button', { name: words('settings.clear') }).click();
    await expect(page.locator('.fixed li')).toHaveCount(4);
    await expect(search).toHaveValue('');

    await page.getByRole('button', { name: words('settings.level.company') }).click();
    await page.getByRole('textbox', { name: words('settings.pick_company') }).fill('volt');
    await expect(page.getByRole('listitem').locator('.menu-item')).toHaveCount(1);
    await expectGoodPage(page, lang);
    await page.getByRole('listitem').locator('.menu-item').click();
    await expect(page.locator('tbody tr').first()).toBeVisible();
    await expectGoodPage(page, lang);
  });

  test('Back closes the drawer, and Escape clears the address', async ({ page }) => {
    await page.goto(page1);
    await page.locator('tbody .name').first().click();
    await expect(page.getByRole('dialog')).toBeVisible();
    await page.goBack();
    await expect(page.getByRole('dialog')).toHaveCount(0);
    await page.locator('tbody .name').first().click();
    await expect(page).toHaveURL(/key=/);
    await page.keyboard.press('Escape');
    await expect(page).not.toHaveURL(/key=/);
  });

  test('says so while it loads, on a fault, without a connection and without permission', async ({ page, lang, words }) => {
    const list = /\/api\/admin\/settings(\?|$)/;
    const one = /\/api\/admin\/settings\/sample/;
    for (const [where, address] of [
      [list, page1],
      [one, `${page1}?key=${key}`],
    ] as const) {
      const part = where === one ? page.getByRole('dialog') : page.locator('main');
      let free = () => {};
      const wait = new Promise<void>((done) => (free = done));
      await page.route(where, async (route) => {
        await wait;
        await route.abort();
      });
      await page.goto(address);
      await expect(part.getByText(words('state.loading'))).toBeAttached();
      free();
      await expect(part.getByRole('heading', { name: words('state.offline_title') })).toBeVisible();
      await expectGoodPage(page, lang);

      await page.unroute(where);
      await page.route(where, (route) => route.fulfill({ status: 500, body: '' }));
      await part.getByRole('button', { name: words('state.retry') }).click();
      await expect(part.getByRole('heading', { name: words('state.error_title') })).toBeVisible();
      await expectGoodPage(page, lang);

      await page.unroute(where);
      await part.getByRole('button', { name: words('state.retry') }).click();
      await expect(where === one ? part.locator('[data-now]') : part.locator('.fixed')).toBeVisible();
    }

    await page.route(list, (route) => route.fulfill({ status: 403, json: { code: 'not_allowed', title: 'x', status: 403 } }));
    await page.goto(page1);
    await expect(page.getByRole('heading', { name: words('state.denied_title') })).toBeVisible();
    await expectGoodPage(page, lang);
  });
});
