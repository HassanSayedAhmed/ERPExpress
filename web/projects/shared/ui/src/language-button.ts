import { Component, inject } from '@angular/core';
import { Language } from '@erp/texts';

/** Shows the other language in its own words, so a person who cannot read this page finds it. */
@Component({
  selector: 'erp-language-button',
  template: `<button
    type="button"
    class="btn btn-ghost"
    [lang]="language.other()"
    (click)="language.use(language.other())"
  >
    {{ language.other() === 'en' ? 'English' : 'العربية' }}
  </button>`,
})
export class LanguageButton {
  protected readonly language = inject(Language);
}
