import { Component, inject } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, MatToolbarModule, MatButtonModule, MatIconModule, MatMenuModule],
  template: `
    <mat-toolbar class="topbar">
      <div class="brand">
        <div class="brand__logo"><mat-icon>directions_car</mat-icon></div>
        <div class="brand__text">
          <span class="brand__title">FleetHub</span>
          <span class="brand__sub">Vehicle Fleet Management</span>
        </div>
      </div>

      <span class="spacer"></span>

      @if (auth.user(); as user) {
        <button [matMenuTriggerFor]="menu" class="user-chip">
          <div class="avatar">{{ initials(user.fullName) }}</div>
          <div class="user-chip__text">
            <span class="user-chip__name">{{ user.fullName }}</span>
            <span class="user-chip__email">{{ user.email }}</span>
          </div>
          <mat-icon class="chevron">expand_more</mat-icon>
        </button>
        <mat-menu #menu="matMenu">
          <button mat-menu-item disabled>
            <mat-icon>account_circle</mat-icon>
            <span>{{ user.email }}</span>
          </button>
          <button mat-menu-item (click)="logout()">
            <mat-icon>logout</mat-icon>
            <span>Sign out</span>
          </button>
        </mat-menu>
      }
    </mat-toolbar>

    <main class="content">
      <router-outlet />
    </main>
  `,
  styles: [`
    .topbar {
      position: sticky; top: 0; z-index: 10;
      background: #ffffff;
      border-bottom: 1px solid #e2e8f0;
      box-shadow: 0 1px 3px rgba(15, 23, 42, 0.04);
      height: 68px;
    }
    .brand { display: flex; align-items: center; gap: 12px; }
    .brand__logo {
      width: 40px; height: 40px; border-radius: 11px;
      display: flex; align-items: center; justify-content: center;
      background: linear-gradient(135deg, var(--brand-1), var(--brand-2));
      color: #fff;
    }
    .brand__text { display: flex; flex-direction: column; line-height: 1.1; }
    .brand__title { font-weight: 700; font-size: 17px; color: #0f172a; }
    .brand__sub { font-size: 12px; color: #94a3b8; }

    .user-chip {
      display: inline-flex; align-items: center; flex-direction: row; flex-wrap: nowrap; gap: 8px;
      height: 48px; padding: 0 10px; border-radius: 12px;
      background: transparent; border: none; cursor: pointer;
      outline: none;
    }
    .user-chip:hover { background: #f1f5f9; }
    .user-chip__text { display: flex; flex-direction: column; line-height: 1.15; text-align: left; }
    .user-chip__name { font-weight: 600; font-size: 14px; color: #0f172a; }
    .user-chip__email { font-size: 11px; color: #94a3b8; }
    .avatar {
      width: 34px; height: 34px; border-radius: 50%; flex: none;
      display: flex; align-items: center; justify-content: center;
      background: linear-gradient(135deg, var(--brand-1), var(--brand-2));
      color: #fff; font-weight: 600; font-size: 13px;
    }
    .chevron { font-size: 20px; width: 20px; height: 20px; color: #94a3b8; flex: none; }
    .content { max-width: 1200px; margin: 0 auto; padding: 28px 24px 48px; }
    @media (max-width: 600px) {
      .user-chip__text, .brand__sub { display: none; }
    }
  `]
})
export class MainLayoutComponent {
  readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  initials(name: string): string {
    return name.split(' ').map((p) => p[0]).slice(0, 2).join('').toUpperCase();
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
