// interceptors/handle-error.interceptor.ts
import { HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { catchError, switchMap, throwError } from 'rxjs';
import { Auth } from '../services/auth';

export const handleErrorInterceptor: HttpInterceptorFn = (
  req: HttpRequest<any>,
  next: HttpHandlerFn
): any => {
  const auth = inject(Auth);
  const router = inject(Router);
  const toastr = inject(ToastrService);

  // Add token to request if available
  const myToken = auth.getAccessToken();
  if (myToken) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${myToken}`,
      },
      withCredentials: true
    });
  }

  return next(req).pipe(
    catchError((err: any) => {
      // Handle 401/403 errors (Unauthorized/Forbidden)
      if (err.status === 401 || err.status === 403) {
        // Don't retry if it's already a refresh token request
        if (req.url.includes('refresh-token')) {
          toastr.warning('Session expired, please login again');
          auth.removeAccessToken();
          router.navigate(['/login']);
          return throwError(() => err);
        }

        // Try to refresh token
        return auth.refreshToken().pipe(
          switchMap((data: any) => {
            if (data && data.accessToken) {
              // Retry the original request with new token
              const clonedReq = req.clone({
                setHeaders: {
                  Authorization: `Bearer ${data.accessToken}`,
                },
                withCredentials: true,
              });
              return next(clonedReq);
            } else {
              throw new Error('Failed to refresh token');
            }
          }),
          catchError((refreshErr: any) => {
            toastr.warning('Session expired, please login again');
            router.navigate(['/login']);
            auth.removeAccessToken();
            return throwError(() => refreshErr);
          })
        );
      }

      // Handle other errors
      if (err.status === 400) {
        const errorMsg = err.error?.message || 'Bad request';
        toastr.error(errorMsg);
      } else if (err.status === 500) {
        toastr.error('Server error, please try again later');
      }

      return throwError(() => err);
    })
  );
};