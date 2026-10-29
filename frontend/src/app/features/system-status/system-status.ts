import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of } from 'rxjs';
import { HealthService } from '../../core/health/health.service';

type ApiState = 'checking' | 'healthy' | 'unhealthy' | 'unreachable';

// Phase 0 developer page: proves Angular can reach the API.
// Text moves to the i18n files (en/mr/hi) in Phase 3.
@Component({
  selector: 'app-system-status',
  templateUrl: './system-status.html',
  styleUrl: './system-status.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SystemStatus {
  private readonly health = inject(HealthService);

  protected readonly state = toSignal(
    this.health.check().pipe(
      map((status): ApiState => (status === 'Healthy' ? 'healthy' : 'unhealthy')),
      catchError(() => of<ApiState>('unreachable')),
    ),
    { initialValue: 'checking' as ApiState },
  );
}
