import { Pipe, PipeTransform } from '@angular/core';

/** '4821' → 'XXXX XXXX 4821'. Only the last 4 digits are ever stored, so that is all we can show. */
@Pipe({ name: 'maskAadhaar' })
export class MaskAadhaarPipe implements PipeTransform {
  transform(last4: string | null | undefined): string {
    return last4 ? `XXXX XXXX ${last4}` : '—';
  }
}
