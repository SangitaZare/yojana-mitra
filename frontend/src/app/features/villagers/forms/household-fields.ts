import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { TranslatePipe } from '@ngx-translate/core';
import { LanguageService } from '../../../core/i18n/language.service';
import { COOKING_FUELS, HOUSE_TYPES, RATION_CARD_TYPES, Village } from '../villagers.models';
import { HouseholdForm } from './family-forms';

/** The family's own fields: village, ration card, house, cooking fuel, LPG, income. */
@Component({
  selector: 'app-household-fields',
  imports: [ReactiveFormsModule, MatCheckboxModule, MatFormFieldModule, MatInputModule, MatSelectModule, TranslatePipe],
  template: `
    <div class="grid" [formGroup]="form()">
      <mat-form-field appearance="outline">
        <mat-label>{{ 'household.village' | translate }}</mat-label>
        <mat-select formControlName="villageId">
          @for (village of villages(); track village.id) {
            <mat-option [value]="village.id">{{ language.language() === 'en' ? village.nameEn : village.nameMr }}</mat-option>
          }
        </mat-select>
        @if (form().controls.villageId.hasError('required')) {
          <mat-error>{{ 'errors.required' | translate }}</mat-error>
        }
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>{{ 'household.rationCardType' | translate }}</mat-label>
        <mat-select formControlName="rationCardType">
          @for (value of rationCardTypes; track value) {
            <mat-option [value]="value">{{ 'enums.rationCard.' + value | translate }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>{{ 'household.houseType' | translate }}</mat-label>
        <mat-select formControlName="houseType">
          @for (value of houseTypes; track value) {
            <mat-option [value]="value">{{ 'enums.houseType.' + value | translate }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>{{ 'household.cookingFuel' | translate }}</mat-label>
        <mat-select formControlName="cookingFuel">
          @for (value of cookingFuels; track value) {
            <mat-option [value]="value">{{ 'enums.cookingFuel.' + value | translate }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>{{ 'household.annualIncome' | translate }}</mat-label>
        <input matInput type="number" min="0" step="1000" formControlName="annualIncomeRupees" />
        @if (form().controls.annualIncomeRupees.hasError('min')) {
          <mat-error>{{ 'errors.min' | translate }}</mat-error>
        }
      </mat-form-field>

      <mat-checkbox formControlName="hasLpgConnection" class="lpg">{{ 'household.hasLpg' | translate }}</mat-checkbox>
    </div>
  `,
  styleUrl: './form-grid.scss',
  styles: `.lpg { align-self: center; }`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HouseholdFields {
  readonly form = input.required<HouseholdForm>();
  readonly villages = input.required<Village[]>();

  protected readonly language = inject(LanguageService);
  protected readonly rationCardTypes = RATION_CARD_TYPES;
  protected readonly houseTypes = HOUSE_TYPES;
  protected readonly cookingFuels = COOKING_FUELS;
}
