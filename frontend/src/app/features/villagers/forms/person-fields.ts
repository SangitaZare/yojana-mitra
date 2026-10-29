import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { TranslatePipe } from '@ngx-translate/core';
import { GENDERS, MARITAL_STATUSES } from '../villagers.models';
import { PersonForm } from './family-forms';

/**
 * The fields of one person. The parent owns the form group and passes it in (@Input),
 * so the same fields serve the register page, "add member" and "edit".
 */
@Component({
  selector: 'app-person-fields',
  imports: [ReactiveFormsModule, MatCheckboxModule, MatFormFieldModule, MatInputModule, MatSelectModule, TranslatePipe],
  templateUrl: './person-fields.html',
  styleUrl: './form-grid.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PersonFields {
  readonly form = input.required<PersonForm>();
  /** When editing: last 4 digits of the stored mobile, shown as a hint ("leave empty to keep"). */
  readonly currentMobileLast4 = input<string | null>(null);

  protected readonly genders = GENDERS;
  protected readonly maritalStatuses = MARITAL_STATUSES;
}
