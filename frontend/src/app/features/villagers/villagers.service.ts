import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ConsentInput,
  HouseholdDetail,
  HouseholdDetailsInput,
  HouseholdListItem,
  HouseholdQuery,
  PagedResult,
  PersonDetailsInput,
  RegisteredHousehold,
  RegisterHouseholdRequest,
  RelationToHead,
  Village,
} from './villagers.models';

/** All calls for families, members and villages. The auth interceptor adds the token. */
@Injectable({ providedIn: 'root' })
export class VillagersService {
  private readonly http = inject(HttpClient);
  private readonly api = `${environment.apiUrl}/api`;

  getHouseholds(query: HouseholdQuery): Observable<PagedResult<HouseholdListItem>> {
    let params = new HttpParams().set('page', query.page).set('pageSize', query.pageSize);
    if (query.villageId) {
      params = params.set('villageId', query.villageId);
    }
    if (query.search.trim()) {
      params = params.set('search', query.search.trim());
    }
    return this.http.get<PagedResult<HouseholdListItem>>(`${this.api}/households`, { params });
  }

  getHousehold(id: number): Observable<HouseholdDetail> {
    return this.http.get<HouseholdDetail>(`${this.api}/households/${id}`);
  }

  register(request: RegisterHouseholdRequest): Observable<RegisteredHousehold> {
    return this.http.post<RegisteredHousehold>(`${this.api}/households`, request);
  }

  updateHousehold(id: number, household: HouseholdDetailsInput): Observable<void> {
    return this.http.put<void>(`${this.api}/households/${id}`, household);
  }

  deleteHousehold(id: number): Observable<void> {
    return this.http.delete<void>(`${this.api}/households/${id}`);
  }

  addMember(householdId: number, person: PersonDetailsInput, relationToHead: RelationToHead, consent: ConsentInput): Observable<number> {
    return this.http.post<number>(`${this.api}/households/${householdId}/members`, { person, relationToHead, consent });
  }

  updatePerson(personId: number, person: PersonDetailsInput, relationToHead: RelationToHead): Observable<void> {
    return this.http.put<void>(`${this.api}/people/${personId}`, { person, relationToHead });
  }

  getVillages(): Observable<Village[]> {
    return this.http.get<Village[]>(`${this.api}/villages`);
  }
}
