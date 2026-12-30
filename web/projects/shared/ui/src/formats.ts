import { Injectable, computed, inject } from '@angular/core';
import { CurrentCompany } from '@erp/api';
import { Language } from '@erp/texts';

export type ValueKind =
  'text' | 'number' | 'money' | 'date' | 'time' | 'yes_no' | 'choice' | 'record';

/** A day without a time is text such as 2026-12-01, the same as in the API. */
export function addDays(day: string, days: number): string {
  const date = new Date(`${day}T00:00:00Z`);
  date.setUTCDate(date.getUTCDate() + days);
  return date.toISOString().slice(0, 10);
}

/** The same day of another month, or its last day when the month is shorter. */
export function addMonths(day: string, months: number): string {
  const [year, month, date] = day.split('-').map(Number);
  const last = new Date(Date.UTC(year, month - 1 + months + 1, 0));
  last.setUTCDate(Math.min(date, last.getUTCDate()));
  return last.toISOString().slice(0, 10);
}

/** Reads what a person types: 1/12/2026, 1-12-26, 2026-12-01, and Arabic digits. The day comes before the month. */
export function readDay(text: string, today: string): string | null {
  const plain = text
    .trim()
    .replace(/[٠-٩]/g, (d) => String('٠١٢٣٤٥٦٧٨٩'.indexOf(d)))
    .split(/[\s/.\-،]+/);
  if (plain.length < 2 || plain.length > 3 || !plain.every((p) => /^\d{1,4}$/.test(p))) {
    return null;
  }

  const parts = plain[0].length === 4 ? [...plain].reverse() : plain;
  const [day, month] = parts.map(Number);
  const year = parts.length === 3 ? Number(parts[2]) : Number(today.slice(0, 4));
  const date = new Date(Date.UTC(year < 100 ? 2000 + year : year, month - 1, day));
  return date.getUTCDate() === day &&
    date.getUTCMonth() === month - 1 &&
    date.getUTCFullYear() >= 1900
    ? date.toISOString().slice(0, 10)
    : null;
}

/** Numbers and dates as the design writes them: Western digits in both languages, and the time of the company. */
@Injectable({ providedIn: 'root' })
export class Formats {
  private readonly language = inject(Language);
  private readonly company = inject(CurrentCompany);
  private readonly locale = computed(() =>
    this.language.current() === 'ar' ? 'ar-EG-u-nu-latn' : 'en-GB',
  );
  /** Saturday. It becomes a setting of the company with the settings of stage 2. */
  readonly weekStart = 6;

  private readonly days = computed(() =>
    this.dates({ day: 'numeric', month: 'long', year: 'numeric' }),
  );
  private readonly numbers = computed(
    () => new Intl.NumberFormat(this.locale(), { maximumFractionDigits: 6 }),
  );

  number(value: number | string): string {
    return this.numbers().format(Number(value));
  }

  /** Any value of a row as text. Yes and no have their own words in the texts, so they are not here. */
  show(
    kind: ValueKind,
    value: unknown,
    choices: readonly { value: string; name: string }[] = [],
  ): string {
    if (value === null || value === undefined) {
      return '';
    }

    if (typeof value === 'object' && 'amount' in value && 'currency' in value) {
      return this.money(value as { amount: string; currency: string });
    }

    const text = String(value as string | number | boolean);
    switch (kind) {
      case 'number':
        return this.number(text);
      case 'date':
        return this.date(text);
      case 'time':
        return this.time(text);
      case 'choice':
        return choices.find((c) => c.value === text)?.name ?? text;
      default:
        return text;
    }
  }

  /** 1,299 ج.م in Arabic, EGP 1,299 in English. */
  money({ amount, currency }: { amount: string; currency: string }): string {
    const number = this.number(amount);
    return this.language.current() === 'ar'
      ? `${number} ${{ EGP: 'ج.م', SAR: 'ر.س', AED: 'د.إ' }[currency] ?? currency}`
      : `${currency} ${number}`;
  }

  /** 1 ديسمبر 2026 */
  date(day: string): string {
    return this.days().format(new Date(`${day}T00:00:00Z`));
  }

  /** 1 ديسمبر 2026 · 11:58 ص. The administration looks at many companies, so it can say the zone. */
  time(at: string, zone = this.company.timeZone()): string {
    const moment = new Date(at);
    const clock = new Intl.DateTimeFormat(this.locale(), {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true,
      timeZone: zone,
    });
    return `${this.date(this.dayOf(moment, zone))} · ${clock.format(moment)}`;
  }

  /** من دقيقتين. After a day, the date and the time say more. */
  ago(at: string): string {
    const minutes = Math.floor((Date.now() - new Date(at).getTime()) / 60_000);
    const isArabic = this.language.current() === 'ar';
    if (minutes < 1) {
      return isArabic ? 'دلوقتي' : 'just now';
    }

    if (minutes >= 24 * 60) {
      return this.time(at);
    }

    const words = new Intl.RelativeTimeFormat(this.locale());
    const text =
      minutes < 60
        ? words.format(-minutes, 'minute')
        : words.format(-Math.floor(minutes / 60), 'hour');
    // The browser writes «قبل دقيقتين», and the design writes «من دقيقتين».
    return isArabic ? text.replace(/^قبل /, 'من ') : text;
  }

  today(zone = this.company.timeZone()): string {
    return this.dayOf(new Date(), zone);
  }

  month(day: string): string {
    return this.dates({ month: 'long', year: 'numeric' }).format(new Date(`${day}T00:00:00Z`));
  }

  /** The seven names, from the first day of the week. 7 January 2024 was a Sunday. */
  weekdays(): { short: string; long: string }[] {
    const short = this.dates({ weekday: 'short' });
    const long = this.dates({ weekday: 'long' });
    return [0, 1, 2, 3, 4, 5, 6].map((i) => {
      const day = new Date(Date.UTC(2024, 0, 7 + this.weekStart + i));
      return { short: short.format(day), long: long.format(day) };
    });
  }

  /** The day in the company at a moment. */
  private dayOf(moment: Date, zone: string): string {
    return new Intl.DateTimeFormat('en-CA', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      timeZone: zone,
    }).format(moment);
  }

  private dates(parts: Intl.DateTimeFormatOptions): Intl.DateTimeFormat {
    return new Intl.DateTimeFormat(this.locale(), { ...parts, timeZone: 'UTC' });
  }
}
