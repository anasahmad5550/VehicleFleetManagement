import { Component } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';

/** Decorative marketing panel shared by the login and register screens. */
@Component({
  selector: 'app-auth-branding',
  imports: [MatIconModule],
  template: `
    <div class="brand-panel">
      <div class="brand-panel__logo">
        <mat-icon>directions_car</mat-icon>
        <span>FleetHub</span>
      </div>

      <div class="brand-panel__hero">
        <h2>Manage your entire fleet in one place.</h2>
        <p>Track vehicles, monitor status, and keep your records organized with a fast, modern dashboard.</p>
      </div>

      <ul class="brand-panel__features">
        <li><mat-icon>verified_user</mat-icon> Secure JWT authentication</li>
        <li><mat-icon>table_chart</mat-icon> Powerful search, sort &amp; pagination</li>
        <li><mat-icon>bolt</mat-icon> Real-time CRUD management</li>
      </ul>
    </div>
  `,
  styles: [`
    .brand-panel {
      background: linear-gradient(150deg, #1e40af 0%, #2563eb 55%, #3b82f6 100%);
      color: #fff;
      padding: 48px 44px;
      display: flex;
      flex-direction: column;
      gap: 40px;
      position: relative;
      overflow: hidden;
    }
    .brand-panel::after {
      content: '';
      position: absolute; right: -80px; bottom: -80px;
      width: 280px; height: 280px; border-radius: 50%;
      background: rgba(255, 255, 255, 0.08);
    }
    .brand-panel__logo { display: flex; align-items: center; gap: 10px; font-size: 22px; font-weight: 700; }
    .brand-panel__logo mat-icon { font-size: 28px; width: 28px; height: 28px; }
    .brand-panel__hero h2 { font-size: 30px; line-height: 1.25; margin: 0 0 14px; font-weight: 700; }
    .brand-panel__hero p { font-size: 15px; opacity: 0.85; margin: 0; max-width: 360px; }
    .brand-panel__features { list-style: none; padding: 0; margin: 0; display: flex; flex-direction: column; gap: 16px; }
    .brand-panel__features li { display: flex; align-items: center; gap: 12px; font-size: 14px; opacity: 0.95; }
    .brand-panel__features mat-icon {
      background: rgba(255,255,255,0.15); border-radius: 8px; padding: 5px;
      font-size: 20px; width: 20px; height: 20px; box-sizing: content-box;
    }
    @media (max-width: 880px) { .brand-panel { display: none; } }
  `]
})
export class AuthBrandingComponent {}
