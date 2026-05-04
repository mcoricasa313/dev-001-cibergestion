import { Injectable, NgZone, inject } from '@angular/core';
import { merge, fromEvent, Subscription, timer } from 'rxjs';
import { AuthService } from './auth.service';

const IDLE_MS = 5 * 60 * 1000;

@Injectable({ providedIn: 'root' })
export class IdleTimeoutService {
  private readonly zone = inject(NgZone);
  private readonly auth = inject(AuthService);

  private activitySub?: Subscription;
  private pollSub?: Subscription;

  constructor() {
    this.auth.logout$.subscribe(() => this.stop());
  }

  start(): void {
    this.stop();

    let last = Date.now();

    this.zone.runOutsideAngular(() => {
      const reset = () => {
        last = Date.now();
      };

      const events = merge(
        fromEvent(document, 'mousemove'),
        fromEvent(document, 'keydown'),
        fromEvent(document, 'click'),
        fromEvent(document, 'scroll')
      );

      this.activitySub = events.subscribe(() => reset());

      this.pollSub = timer(0, 1000).subscribe(() => {
        if (!this.auth.isAuthenticated()) {
          this.stop();
          return;
        }

        if (Date.now() - last > IDLE_MS) {
          this.zone.run(() => this.auth.logout());
        }
      });
    });
  }

  stop(): void {
    this.activitySub?.unsubscribe();
    this.pollSub?.unsubscribe();
    this.activitySub = undefined;
    this.pollSub = undefined;
  }
}
