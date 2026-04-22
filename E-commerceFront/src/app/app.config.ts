import { ApplicationConfig, importProvidersFrom, provideBrowserGlobalErrorListeners, provideZonelessChangeDetection } from '@angular/core';
import { provideRouter, withViewTransitions } from '@angular/router';

import { routes } from './app.routes';
import { HttpClientModule, provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideToastr } from 'ngx-toastr';
import { handleErrorInterceptor } from './core/interceptors/handle-error-interceptor';
import { API_URL } from './core/token/token';
import { environment } from './core/environment/environment.dev';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZonelessChangeDetection(),
    provideRouter(routes,withViewTransitions()),
    importProvidersFrom([
      HttpClientModule
    ]),
    provideAnimations(),
    provideHttpClient(withFetch(),withInterceptors([handleErrorInterceptor])),
        provideToastr({
      timeOut: 10000,
      positionClass: 'toast-bottom-right',
      preventDuplicates: true,
    }),
        { provide: API_URL, useValue: environment.apiUrl },
  ]
};
