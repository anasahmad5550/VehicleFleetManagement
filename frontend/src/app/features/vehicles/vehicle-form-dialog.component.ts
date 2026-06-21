import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { FUEL_TYPES, FuelType, VEHICLE_STATUSES, VEHICLE_TYPES, VehicleStatus, VehicleType } from '../../core/models/enums';
import { Vehicle, VehiclePayload } from '../../core/models/vehicle.model';
import { VehicleService } from '../../core/services/vehicle.service';

export interface VehicleFormData {
  vehicle?: Vehicle;
}

@Component({
  selector: 'app-vehicle-form-dialog',
  imports: [
    CommonModule, ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule, MatDividerModule
  ],
  template: `
    <div class="dlg">

      <!-- Branded header -->
      <div class="dlg__header">
        <div class="dlg__header-icon">
          <mat-icon>{{ isEdit ? 'edit_note' : 'add_circle' }}</mat-icon>
        </div>
        <div class="dlg__header-text">
          <h2>{{ isEdit ? 'Edit Vehicle' : 'Add New Vehicle' }}</h2>
          <p>{{ isEdit ? 'Update the vehicle details below.' : 'Fill in the details to add a vehicle to your fleet.' }}</p>
        </div>
      </div>

      <div class="dlg__body">
        <form [formGroup]="form" id="vehicleForm" (ngSubmit)="submit()">

          <!-- Section: Basic Info -->
          <div class="section-label">Basic Information</div>
          <div class="row">
            <mat-form-field appearance="outline" class="field">
              <mat-label>Make</mat-label>
              <mat-icon matPrefix class="field-icon">business</mat-icon>
              <input matInput formControlName="make" placeholder="e.g. Toyota" />
              <mat-error>Make is required</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="field">
              <mat-label>Model</mat-label>
              <mat-icon matPrefix class="field-icon">directions_car</mat-icon>
              <input matInput formControlName="model" placeholder="e.g. Camry" />
              <mat-error>Model is required</mat-error>
            </mat-form-field>
          </div>

          <div class="row">
            <mat-form-field appearance="outline" class="field">
              <mat-label>Year</mat-label>
              <mat-icon matPrefix class="field-icon">calendar_today</mat-icon>
              <input matInput type="number" formControlName="year" placeholder="2024" />
              <mat-error>Enter a valid 4-digit year</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="field">
              <mat-label>Vehicle Type</mat-label>
              <mat-icon matPrefix class="field-icon">category</mat-icon>
              <mat-select formControlName="vehicleType">
                @for (t of vehicleTypes; track t) {
                  <mat-option [value]="t">{{ t }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
          </div>

          <div class="row">
            <mat-form-field appearance="outline" class="field">
              <mat-label>Color</mat-label>
              <mat-icon matPrefix class="field-icon">palette</mat-icon>
              <input matInput formControlName="color" placeholder="e.g. Silver" />
              <mat-error>Color is required</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="field">
              <mat-label>VIN</mat-label>
              <mat-icon matPrefix class="field-icon">pin</mat-icon>
              <input matInput formControlName="vin" placeholder="11–17 characters" maxlength="17" style="text-transform:uppercase" />
              @if (form.controls.vin.hasError('required')) {
                <mat-error>VIN is required</mat-error>
              } @else if (form.controls.vin.hasError('minlength') || form.controls.vin.hasError('maxlength')) {
                <mat-error>VIN must be 11–17 characters</mat-error>
              }
            </mat-form-field>
          </div>

          <!-- Section: Specs & Pricing -->
          <div class="section-label" style="margin-top:8px">Specs & Pricing</div>
          <div class="row">
            <mat-form-field appearance="outline" class="field">
              <mat-label>Mileage (km)</mat-label>
              <mat-icon matPrefix class="field-icon">speed</mat-icon>
              <input matInput type="number" formControlName="mileage" placeholder="0" />
              <mat-error>Mileage cannot be negative</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="field">
              <mat-label>Fuel Type</mat-label>
              <mat-icon matPrefix class="field-icon">local_gas_station</mat-icon>
              <mat-select formControlName="fuelType">
                @for (f of fuelTypes; track f) {
                  <mat-option [value]="f">{{ f }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
          </div>

          <div class="row">
            <mat-form-field appearance="outline" class="field">
              <mat-label>Status</mat-label>
              <mat-icon matPrefix class="field-icon">info</mat-icon>
              <mat-select formControlName="status">
                @for (s of statuses; track s) {
                  <mat-option [value]="s">{{ s }}</mat-option>
                }
              </mat-select>
            </mat-form-field>

            <mat-form-field appearance="outline" class="field">
              <mat-label>Price (USD)</mat-label>
              <mat-icon matPrefix class="field-icon">attach_money</mat-icon>
              <input matInput type="number" formControlName="price" placeholder="24500" />
              <mat-error>Price must be greater than 0</mat-error>
            </mat-form-field>
          </div>

        </form>
      </div>

      <!-- Footer -->
      <div class="dlg__footer">
        <button class="btn-cancel" type="button" (click)="dialogRef.close()">Cancel</button>
        <button class="btn-save" type="submit" form="vehicleForm" [disabled]="saving()">
          @if (saving()) {
            <mat-spinner diameter="18" class="btn-spinner"></mat-spinner>
          } @else {
            <mat-icon>{{ isEdit ? 'save' : 'add' }}</mat-icon>
          }
          {{ isEdit ? 'Save Changes' : 'Add Vehicle' }}
        </button>
      </div>
    </div>
  `,
  styles: [`
    .dlg { width: 100%; display: flex; flex-direction: column; overflow: hidden; }

    /* ── Header ─────────────────────────────────────────────────── */
    .dlg__header {
      display: flex; align-items: center; gap: 16px;
      padding: 20px 24px 16px;
      background: linear-gradient(135deg, #eff6ff 0%, #f0f9ff 100%);
      border-bottom: 1px solid #e2e8f0;
      flex-shrink: 0;
    }
    .dlg__header-icon {
      width: 52px; height: 52px; border-radius: 14px; flex: none;
      display: flex; align-items: center; justify-content: center;
      background: linear-gradient(135deg, var(--brand-1), var(--brand-2));
      color: #fff; box-shadow: 0 4px 12px rgba(37, 99, 235, 0.3);
    }
    .dlg__header-icon mat-icon { font-size: 26px; width: 26px; height: 26px; }
    .dlg__header-text h2 { margin: 0; font-size: 20px; font-weight: 700; color: #0f172a; }
    .dlg__header-text p  { margin: 3px 0 0; font-size: 13px; color: #64748b; }

    /* ── Content / Form ─────────────────────────────────────────── */
    .dlg__body {
      padding: 16px 24px 0;
      overflow: hidden;
    }
    .section-label {
      font-size: 11px; font-weight: 700; text-transform: uppercase;
      letter-spacing: 0.08em; color: #94a3b8;
      margin: 0 0 4px;
    }
    .row {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 0 16px;
      margin-bottom: 0;
    }
    .field { width: 100%; }
    .field-icon { font-size: 18px; width: 18px; height: 18px; color: #94a3b8; margin-right: 4px; }

    /* ── Footer ─────────────────────────────────────────────────── */
    .dlg__footer {
      display: flex; align-items: center; justify-content: flex-end; gap: 10px;
      padding: 16px 24px 20px;
      border-top: 1px solid #f1f5f9;
    }
    .btn-cancel {
      height: 42px; padding: 0 20px; border-radius: 10px;
      border: 1px solid #e2e8f0; background: #fff; color: #475569;
      font-size: 14px; font-weight: 500; cursor: pointer;
      transition: background 0.15s;
    }
    .btn-cancel:hover { background: #f8fafc; }
    .btn-save {
      height: 42px; padding: 0 22px; border-radius: 10px; border: none;
      background: linear-gradient(135deg, var(--brand-1), var(--brand-2));
      color: #fff; font-size: 14px; font-weight: 600; cursor: pointer;
      display: inline-flex; align-items: center; gap: 6px;
      box-shadow: 0 2px 8px rgba(37,99,235,0.25);
      transition: opacity 0.15s;
    }
    .btn-save:hover { opacity: 0.9; }
    .btn-save:disabled { opacity: 0.5; cursor: not-allowed; }
    .btn-save mat-icon { font-size: 18px; width: 18px; height: 18px; }
    .btn-spinner { display: inline-flex; }

    @media (max-width: 520px) {
      .row { grid-template-columns: 1fr; }
      .dlg__header { padding: 16px; }
      mat-dialog-content { padding: 16px !important; }
      .dlg__footer { padding: 12px 16px 16px; }
    }
  `]
})
export class VehicleFormDialogComponent {
  private fb = inject(FormBuilder);
  private service = inject(VehicleService);
  readonly data = inject<VehicleFormData>(MAT_DIALOG_DATA);

  readonly vehicleTypes = VEHICLE_TYPES;
  readonly fuelTypes = FUEL_TYPES;
  readonly statuses = VEHICLE_STATUSES;
  readonly saving = signal(false);
  readonly isEdit = !!this.data?.vehicle;

  private currentYear = new Date().getFullYear();

  readonly form = this.fb.nonNullable.group({
    make:        ['',                              [Validators.required, Validators.maxLength(60)]],
    model:       ['',                              [Validators.required, Validators.maxLength(60)]],
    year:        [this.currentYear,                [Validators.required, Validators.min(1900), Validators.max(this.currentYear + 1)]],
    vehicleType: [this.vehicleTypes[0] as VehicleType, [Validators.required]],
    color:       ['',                              [Validators.required, Validators.maxLength(40)]],
    vin:         ['',                              [Validators.required, Validators.minLength(11), Validators.maxLength(17)]],
    mileage:     [0,                               [Validators.required, Validators.min(0)]],
    fuelType:    [this.fuelTypes[0] as FuelType,   [Validators.required]],
    status:      [this.statuses[0] as VehicleStatus, [Validators.required]],
    price:       [null as unknown as number,       [Validators.required, Validators.min(0.01)]]
  });

  constructor(public dialogRef: MatDialogRef<VehicleFormDialogComponent>) {
    if (this.data?.vehicle) {
      const { id, ...rest } = this.data.vehicle;
      this.form.patchValue(rest);
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.saving.set(true);
    const payload = this.form.getRawValue() as VehiclePayload;

    const request$ = this.isEdit
      ? this.service.update(this.data.vehicle!.id, payload)
      : this.service.create(payload);

    request$.subscribe({
      next: (saved) => this.dialogRef.close(saved),
      error: () => this.saving.set(false)
    });
  }
}
