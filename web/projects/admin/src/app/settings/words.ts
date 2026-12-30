import { Injectable, inject } from '@angular/core';
import { Language, Text2, TranslocoService } from '@erp/texts';
import { Formats, IconName } from '@erp/ui';
import { Json, Kind, Level, Range, Shape } from './api';

export const Unlimited = 'unlimited';

const icons: Partial<Record<Level, IconName>> = {
  default: 'box',
  platform: 'globe',
  market: 'pin',
  business_type: 'layers',
  profile: 'note',
  company: 'shop',
};

/** Units that the browser can write with the right word for one, two and many. */
const units: Record<string, string> = {
  minutes: 'minute',
  hours: 'hour',
  days: 'day',
  weeks: 'week',
  months: 'month',
  years: 'year',
  percent: 'percent',
};

/** A value, a level and a market in the words of the person. */
@Injectable({ providedIn: 'root' })
export class SettingWords {
  private readonly texts = inject(TranslocoService);
  private readonly language = inject(Language);
  private readonly formats = inject(Formats);

  value(kind: Kind | null, shape: Shape | null, value: Json): string {
    if (value === null || value === undefined) {
      return kind === 'list' ? this.say('kind.list') : '—';
    }

    const nameOf = (choice: Json) =>
      this.language.pick(shape?.choices.find((c) => c.value === choice)?.name) || String(choice);
    switch (kind) {
      case 'switch':
        return this.say(value ? 'on' : 'off');
      case 'limit':
      case 'number':
        return value === Unlimited
          ? this.say('unlimited')
          : this.number(value as number, shape?.unit);
      case 'amount':
        return this.formats.money(value as { amount: string; currency: string });
      case 'choice':
        return nameOf(value);
      case 'multi_choice':
        return (value as readonly Json[]).map(nameOf).join('، ') || '—';
      case 'object':
      case 'schedule':
        return this.say('kind.object');
      default:
        return String(value as string) || '—';
    }
  }

  number(value: number, unit: string | null | undefined): string {
    const known = unit ? units[unit] : undefined;
    return known
      ? new Intl.NumberFormat(this.language.current() === 'ar' ? 'ar-EG-u-nu-latn' : 'en-GB', {
          style: 'unit',
          unit: known,
          unitDisplay: 'long',
        })
          .format(value)
          // The browser writes «30 يومًا», and the design writes «30 يوم».
          .replace('يومًا', 'يوم')
      : this.formats.number(value);
  }

  /** «المسموح من 1 لـ 5». Empty when everything is allowed. */
  range(range: Range | null, shape: Shape | null): string {
    if (!range) {
      return this.say('range.above');
    }

    if (range.choices) {
      return this.say('range.choices', {
        choices: range.choices.map((c) => this.value('choice', shape, c)).join('، '),
      });
    }

    const [min, max] = [range.min, range.max].map((end) =>
      typeof end === 'number' ? this.number(end, shape?.unit) : '',
    );
    const key = min && max ? 'both' : min ? 'min' : max ? 'max' : '';
    const text = key ? this.say(`range.${key}`, { min, max }) : '';
    return text && range.allowUnlimited ? `${text} ${this.say('range.or_unlimited')}` : text;
  }

  isOutside(range: Range, value: Json): boolean {
    if (value === Unlimited) {
      return !range.allowUnlimited;
    }

    const number =
      typeof value === 'number'
        ? value
        : typeof value === 'object' && value !== null && 'amount' in value
          ? Number(value['amount'])
          : null;
    return (
      number !== null &&
      ((typeof range.min === 'number' && number < range.min) ||
        (typeof range.max === 'number' && number > range.max))
    );
  }

  /** «توقيت مصر» */
  zone(zone: string): string {
    return (
      new Intl.DateTimeFormat(this.language.current(), {
        timeZone: zone,
        timeZoneName: 'longGeneric',
      })
        .formatToParts(0)
        .find((p) => p.type === 'timeZoneName')?.value ?? zone
    );
  }

  pick(text: Text2 | null | undefined): string {
    return this.language.pick(text);
  }

  level(level: Level): string {
    return this.say(`level.${level}`);
  }

  icon(level: Level): IconName {
    return icons[level] ?? 'layers';
  }

  /** The market by its name, or by the name of its country until it has a row of its own (T245). */
  market(code: string, name: Text2 | null): string {
    if (name) {
      return this.language.pick(name);
    }

    try {
      return (
        new Intl.DisplayNames(this.language.current(), { type: 'region' }).of(code.toUpperCase()) ??
        code
      );
    } catch {
      return code;
    }
  }

  say(key: string, words?: Record<string, unknown>): string {
    return this.texts.translate(`settings.${key}`, words);
  }
}

/** Midnight at the start of a day, in a time zone, as the server wants it. */
export function startOf(day: string, zone: string): string {
  const utc = Date.parse(`${day}T00:00:00Z`);
  const shift = (at: number) => {
    const parts = Object.fromEntries(
      new Intl.DateTimeFormat('en-CA', {
        timeZone: zone,
        hourCycle: 'h23',
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit',
      })
        .formatToParts(at)
        .map((p) => [p.type, p.value]),
    ) as Record<string, string>;
    const there = `${parts['year']}-${parts['month']}-${parts['day']}T${parts['hour']}:${parts['minute']}:${parts['second']}Z`;
    return Date.parse(there) - at;
  };
  // Twice, because the clock may move between midnight in UTC and midnight there.
  const first = utc - shift(utc);
  return new Date(utc - shift(first)).toISOString();
}

/** Reads what a person types: 1,500 and ١٥٠٠ and 1.5. */
export function readNumber(text: string): number | null {
  const plain = text
    .trim()
    .replace(/[٠-٩]/g, (d) => String('٠١٢٣٤٥٦٧٨٩'.indexOf(d)))
    .replace(/[,٬\s]/g, '')
    .replace('٫', '.');
  return /^-?\d+(\.\d+)?$/.test(plain) ? Number(plain) : null;
}

export function sameValue(a: Json, b: Json): boolean {
  return JSON.stringify(a) === JSON.stringify(b);
}
