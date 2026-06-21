import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

/** Surfaces API errors as snackbars and logs the user out on 401. */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);
  const auth = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && auth.isAuthenticated()) {
        auth.logout();
        router.navigate(['/login']);
      }

      // Skip the toast for the login 401 — the form shows its own message.
      const isLoginAttempt = req.url.endsWith('/auth/login');
      if (!(error.status === 401 && isLoginAttempt)) {
        snackBar.open(extractMessage(error), 'Dismiss', {
          duration: 4000,
          panelClass: 'snack-error'
        });
      }

      return throwError(() => error);
    })
  );
};

function extractMessage(error: HttpErrorResponse): string {
  if (error.error?.message) return error.error.message;
  if (error.error?.errors) {
    const first = Object.values(error.error.errors)[0];
    if (Array.isArray(first) && first.length) return first[0] as string;
  }
  if (error.status === 0) return 'Cannot reach the server. Is the API running?';
  return 'Something went wrong. Please try again.';
}
