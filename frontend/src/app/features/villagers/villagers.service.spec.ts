import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { VillagersService } from './villagers.service';

describe('VillagersService', () => {
  let service: VillagersService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(VillagersService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('sends search, village and paging as query parameters', () => {
    service.getHouseholds({ villageId: 1, search: '  Laxmi ', page: 2, pageSize: 20 }).subscribe();

    const request = httpTesting.expectOne((r) => r.url === '/api/households');
    expect(request.request.params.get('search')).toBe('Laxmi');
    expect(request.request.params.get('villageId')).toBe('1');
    expect(request.request.params.get('page')).toBe('2');
    expect(request.request.params.get('pageSize')).toBe('20');
    request.flush({ items: [], page: 2, pageSize: 20, totalCount: 0 });
  });

  it('leaves out empty search and "all villages"', () => {
    service.getHouseholds({ villageId: null, search: '   ', page: 1, pageSize: 20 }).subscribe();

    const request = httpTesting.expectOne((r) => r.url === '/api/households');
    expect(request.request.params.has('search')).toBe(false);
    expect(request.request.params.has('villageId')).toBe(false);
    request.flush({ items: [], page: 1, pageSize: 20, totalCount: 0 });
  });

  it('adds a member with person, relation and consent in the body', () => {
    const person = {
      fullNameEn: 'Ganesh Shinde', fullNameMr: null, gender: 'Male' as const, dateOfBirth: '1992-06-10',
      maritalStatus: 'Married' as const, occupation: 'Farmer', aadhaarLast4: null, mobile: null, isStudent: false,
    };

    service.addMember(7, person, 'Son', { given: true, method: 'Verbal' }).subscribe();

    const request = httpTesting.expectOne('/api/households/7/members');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ person, relationToHead: 'Son', consent: { given: true, method: 'Verbal' } });
    request.flush(42);
  });
});
