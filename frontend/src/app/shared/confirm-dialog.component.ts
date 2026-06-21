import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';

export interface ConfirmDialogData {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
}

@Component({
  selector: 'app-confirm-dialog',
  imports: [MatButtonModule, MatDialogModule, MatIconModule],
  template: `
    <div class="confirm">
      <div class="confirm__icon"><mat-icon>warning_amber</mat-icon></div>
      <h2 mat-dialog-title>{{ data.title }}</h2>
      <mat-dialog-content>{{ data.message }}</mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button [mat-dialog-close]="false">{{ data.cancelText ?? 'Cancel' }}</button>
        <button mat-flat-button color="warn" [mat-dialog-close]="true">
          {{ data.confirmText ?? 'Confirm' }}
        </button>
      </mat-dialog-actions>
    </div>
  `,
  styles: [`
    .confirm { padding: 8px 4px; text-align: center; }
    .confirm__icon {
      width: 56px; height: 56px; margin: 4px auto 8px;
      display: flex; align-items: center; justify-content: center;
      border-radius: 50%; background: #fee2e2; color: #dc2626;
    }
    .confirm__icon mat-icon { font-size: 30px; width: 30px; height: 30px; }
    mat-dialog-content { color: #475569; }
    mat-dialog-actions { padding-top: 12px; }
  `]
})
export class ConfirmDialogComponent {
  readonly data = inject<ConfirmDialogData>(MAT_DIALOG_DATA);
  constructor(public dialogRef: MatDialogRef<ConfirmDialogComponent>) {}
}
