import { Pipe, PipeTransform } from '@angular/core';

/** '3410' → '+91 ••••• •3410' (as in the prototype). The API only sends the last 4 digits. */
@Pipe({ name: 'maskMobile' })
export class MaskMobilePipe implements PipeTransform {
  transform(last4: string | null | undefined): string {
    return last4 ? `+91 ••••• •${last4}` : '—';
  }
}
