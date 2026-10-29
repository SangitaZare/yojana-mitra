import { DOCUMENT } from '@angular/common';
import { inject, Injectable } from '@angular/core';
import { fromEvent, merge, startWith, Subscription, switchMap, throttleTime, timer } from 'rxjs';

/** "Shared device" option on the login page: sign out after 15 minutes without any activity. */
export const IDLE_TIMEOUT_MS = 15 * 60 * 1000;

@Injectable({ providedIn: 'root' })
export class IdleLogoutService {
  private readonly document = inject(DOCUMENT);
  private subscription: Subscription | null = null;

  start(onIdle: () => void): void {
    this.stop();
    const activity$ = merge(
      fromEvent(this.document, 'pointerdown'),
      fromEvent(this.document, 'keydown'),
      fromEvent(this.document, 'scroll', { capture: true }),
    ).pipe(throttleTime(1000));

    // Every activity restarts the 15-minute timer; when it finishes, sign out.
    this.subscription = activity$
      .pipe(
        startWith(null),
        switchMap(() => timer(IDLE_TIMEOUT_MS)),
      )
      .subscribe(() => onIdle());
  }

  stop(): void {
    this.subscription?.unsubscribe();
    this.subscription = null;
  }
}
