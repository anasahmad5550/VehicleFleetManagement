import { AfterViewInit, Component, ViewChild, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatSort, MatSortModule, Sort } from '@angular/material/sort';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { Vehicle } from '../../core/models/vehicle.model';
import { statusClass } from '../../core/models/enums';
import { VehicleService } from '../../core/services/vehicle.service';
import { VehicleFormDialogComponent } from './vehicle-form-dialog.component';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog.component';

@Component({
  selector: 'app-vehicle-list',
  imports: [
    CommonModule, ReactiveFormsModule, MatTableModule, MatSortModule, MatPaginatorModule,
    MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, MatTooltipModule,
    MatProgressBarModule, MatDialogModule
  ],
  templateUrl: './vehicle-list.component.html',
  styleUrl: './vehicle-list.component.scss'
})
export class VehicleListComponent implements AfterViewInit {
  private service = inject(VehicleService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  @ViewChild(MatSort) sort!: MatSort;
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  readonly displayedColumns = ['vehicle', 'year', 'vehicleType', 'color', 'vin', 'mileage', 'fuelType', 'status', 'price', 'actions'];
  readonly searchControl = new FormControl('', { nonNullable: true });

  readonly vehicles = signal<Vehicle[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly statusClass = statusClass;

  private page = 0;        // zero-based for the paginator
  private pageSize = 6;
  private sortBy = '';
  private sortDir: 'asc' | 'desc' | '' = '';

  ngAfterViewInit(): void {
    this.searchControl.valueChanges
      .pipe(debounceTime(350), distinctUntilChanged())
      .subscribe(() => {
        this.page = 0;
        if (this.paginator) this.paginator.pageIndex = 0;
        this.load();
      });

    // Defer initial load to the next tick so view children are ready.
    queueMicrotask(() => this.load());
  }

  onSort(sort: Sort): void {
    this.sortBy = sort.direction ? sort.active : '';
    this.sortDir = (sort.direction || '') as 'asc' | 'desc' | '';
    this.page = 0;
    if (this.paginator) this.paginator.pageIndex = 0;
    this.load();
  }

  onPage(event: PageEvent): void {
    this.page = event.pageIndex;
    this.pageSize = event.pageSize;
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.service.getVehicles({
      search: this.searchControl.value.trim() || undefined,
      sortBy: this.sortBy || undefined,
      sortDir: this.sortDir || undefined,
      page: this.page + 1,
      pageSize: this.pageSize
    }).subscribe({
      next: (res) => {
        this.vehicles.set(res.items);
        this.totalCount.set(res.totalCount);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  private readonly dialogConfig = {
    autoFocus: false,
    width: '700px',
    maxWidth: '96vw',
    maxHeight: '96vh',
    panelClass: 'fleet-dialog'
  };

  openCreate(): void {
    this.dialog.open(VehicleFormDialogComponent, { ...this.dialogConfig, data: {} })
      .afterClosed().subscribe((saved) => {
        if (saved) {
          this.notify('Vehicle added successfully.');
          this.load();
        }
      });
  }

  openEdit(vehicle: Vehicle): void {
    this.dialog.open(VehicleFormDialogComponent, { ...this.dialogConfig, data: { vehicle } })
      .afterClosed().subscribe((saved) => {
        if (saved) {
          this.notify('Vehicle updated successfully.');
          this.load();
        }
      });
  }

  confirmDelete(vehicle: Vehicle): void {
    this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete vehicle',
        message: `Remove ${vehicle.make} ${vehicle.model} (VIN ${vehicle.vin})? This cannot be undone.`,
        confirmText: 'Delete'
      },
      autoFocus: false
    }).afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.service.delete(vehicle.id).subscribe(() => {
          this.notify('Vehicle deleted.');
          // Step back a page if we just removed the last row on it.
          if (this.vehicles().length === 1 && this.page > 0) {
            this.page--;
            if (this.paginator) this.paginator.pageIndex = this.page;
          }
          this.load();
        });
      }
    });
  }

  clearSearch(): void {
    this.searchControl.setValue('');
  }

  private notify(message: string): void {
    this.snackBar.open(message, 'Dismiss', { duration: 3000, panelClass: 'snack-success' });
  }
}
