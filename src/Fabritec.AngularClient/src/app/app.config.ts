import { ApplicationConfig, provideZoneChangeDetection } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import {
  AbstractSecurityStorage,
  DefaultLocalStorageService,
  LogLevel,
  provideAuth,
} from 'angular-auth-oidc-client';

import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(),
    {
      provide: AbstractSecurityStorage,
      useClass: DefaultLocalStorageService,
    },
    provideAuth({
      config: {
        authority: 'https://localhost:7000',
        clientId: 'fabritec-angular-client',
        responseType: 'code',
        redirectUrl: 'http://localhost:4200/auth/callback',
        postLogoutRedirectUri: 'http://localhost:4200/',
        scope: 'openid profile email fabritec_api',
        useRefreshToken: false,
        silentRenew: false,
        secureRoutes: ['https://localhost:7002'],
        logLevel: LogLevel.Debug,
      },
    }),
  ],
};
