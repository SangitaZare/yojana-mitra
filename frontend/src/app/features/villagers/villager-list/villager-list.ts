import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorIntl, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { catchError, map, of, startWith, switchMap } from 'rxjs';
import { Permissions } from '../../../core/auth/permissions';
import { LanguageService } from '../../../core/i18n/language.service';
import { TranslatedPaginatorIntl } from '../../../core/i18n/translated-paginator-intl';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { HouseholdListItem, HouseholdQuery, PagedResult } from '../villagers.models';
import { VillagersService } from '../villagers.service';

type ListState =
  | { status: 'loading' }
  | { status: 'error' }
  | { status: 'ready'; result: PagedResult<HouseholdListItem> };

@Component({
  selector: 'app-villager-list',
  imports: [
    DatePipe,
    FormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressBarModule,
    MatSelectModule,
    MatTableModule,
    RouterLink,
    TranslatePipe,
    HasPermissionDirective,
  ],
  // Provided here (not in app.config) so the paginator code stays in this lazy chunk.
  providers: [{ provide: MatPaginatorIntl, useClass: TranslatedPaginatorIntl }],
  templateUrl: './villager-list.html',
  styleUrl: './villager-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VillagerListPage {
  private readonly villagersService = inject(VillagersService);
  protected readonly language = inject(LanguageService);
  protected readonly permissions = Permissions;
  protected readonly columns = ['head', 'village', 'members', 'patraNo', 'registered'];

  /** Everything the list depends on. Changing it reloads the page of results. */
  protected readonly query = signal<HouseholdQuery>({ villageId: null, search: '', page: 1, pageSize: 20 });
  /** Bound to the template-driven search box with [(ngModel)]. */
  protected searchText = '';

  protected readonly villages = toSignal(this.villagersService.getVillages().pipe(catchError(() => of([]))), {
    initialValue: [],
  });

  // switchMap: if the user types again before the answer arrives, the old request is cancelled.
  protected readonly state = toSignal(
    toObservable(this.query).pipe(
      switchMap((query) =>
        this.villagersService.getHouseholds(query).pipe(
          map((result): ListState => ({ status: 'ready', result })),
          catchError(() => of<ListState>({ status: 'error' })),
          startWith<ListState>({ status: 'loading' }),
        ),
      ),
    ),
    { initialValue: { status: 'loading' } as ListState },
  );

  protected search(): void {
    this.query.update((q) => ({ ...q, search: this.searchText, page: 1 }));
  }

  protected clearSearch(): void {
    this.searchText = '';
    this.search();
  }

  protected filterVillage(villageId: number | null): void {
    this.query.update((q) => ({ ...q, villageId, page: 1 }));
  }

  protected changePage(event: PageEvent): void {
    this.query.update((q) => ({ ...q, page: event.pageIndex + 1, pageSize: event.pageSize }));
  }

  protected retry(): void {
    this.query.update((q) => ({ ...q }));
  }
}
