import {
  DOCUMENT,
  Injectable,
  Provider,
  EnvironmentProviders,
  computed,
  inject,
  provideAppInitializer,
  signal,
} from '@angular/core';
import { HttpBackend, HttpClient } from '@angular/common/http';
import {
  Translation,
  TranslocoLoader,
  TranslocoService,
  provideTransloco,
} from '@jsverse/transloco';
import { Directionality } from '@angular/cdk/bidi';
import { firstValueFrom } from 'rxjs';

export { TranslocoDirective, TranslocoPipe, TranslocoService } from '@jsverse/transloco';

export type Lang = 'ar' | 'en';
export interface Text2 {
  ar?: string;
  en?: string;
}

const Saved = 'erp.lang';

/** The language of the screens. It changes at any time, without a reload (FR-050). */
@Injectable({ providedIn: 'root' })
export class Language {
  private readonly texts = inject(TranslocoService);
  private readonly page = inject(DOCUMENT);
  private readonly direction = inject(Directionality);
  private readonly value = signal<Lang>('ar');

  readonly current = this.value.asReadonly();
  readonly other = computed<Lang>(() => (this.value() === 'ar' ? 'en' : 'ar'));

  /** The words load first, so the direction and the words change together. */
  async use(lang: Lang): Promise<void> {
    await firstValueFrom(this.texts.load(lang));
    this.texts.setActiveLang(lang);
    this.page.documentElement.lang = lang;
    const dir = lang === 'ar' ? 'rtl' : 'ltr';
    this.page.documentElement.dir = dir;
    // Menus and dialogs read the direction once, at the start. Without this they open on the wrong side.
    this.direction.valueSignal.set(dir);
    this.direction.change.emit(dir);
    this.value.set(lang);
    this.page.defaultView?.localStorage.setItem(Saved, lang);
  }

  start(): Promise<void> {
    return this.use(this.page.defaultView?.localStorage.getItem(Saved) === 'en' ? 'en' : 'ar');
  }

  /** A name that people wrote in one or two languages. */
  pick(text: Text2 | null | undefined): string {
    return text?.[this.value()] ?? text?.[this.other()] ?? '';
  }
}

@Injectable({ providedIn: 'root' })
class TextFiles implements TranslocoLoader {
  /** Without the interceptors of the API. */
  private readonly http = new HttpClient(inject(HttpBackend));

  getTranslation(lang: string) {
    return this.http.get<Translation>(`/texts/${lang}.json`);
  }
}

export function provideTexts(): (Provider | EnvironmentProviders)[] {
  return [
    provideTransloco({
      config: {
        availableLangs: ['ar', 'en'],
        defaultLang: 'ar',
        fallbackLang: 'ar',
        reRenderOnLangChange: true,
        missingHandler: { useFallbackTranslation: true },
      },
      loader: TextFiles,
    }),
    provideAppInitializer(() => inject(Language).start()),
  ];
}
