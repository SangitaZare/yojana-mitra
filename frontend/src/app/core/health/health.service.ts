import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class HealthService {
  private readonly http = inject(HttpClient);

  /** Calls the API's /health endpoint. It answers with plain text: "Healthy", "Degraded" or "Unhealthy". */
  check(): Observable<string> {
    return this.http.get(`${environment.apiUrl}/health`, { responseType: 'text' });
  }
}
