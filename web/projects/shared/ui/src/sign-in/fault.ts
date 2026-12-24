import { Component, input } from '@angular/core';
import { Problem } from '@erp/api';
import { TranslocoPipe } from '@erp/texts';
import { Icon } from '../icon';

/** The answer of the server when it said no, in its own words. More words can follow it. */
@Component({
  selector: 'erp-fault',
  imports: [Icon, TranslocoPipe],
  template: `
    @if (problem(); as fault) {
      <div class="banner err" role="alert">
        <erp-icon name="warning" />
        <span>
          {{
            fault.title ||
              ('state.' + (fault.code === 'offline' ? 'offline' : 'error') + '_text' | transloco)
          }}
          <ng-content />
        </span>
      </div>
    }
  `,
  // No box of its own, so that an empty one leaves no gap in the page.
  styles: `
    :host {
      display: contents;
    }
  `,
})
export class Fault {
  readonly problem = input.required<Problem | null>();
}
