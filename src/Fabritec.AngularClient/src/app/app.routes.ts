import { Routes } from '@angular/router';

import { apiTestComponent } from './pages/api-test.component';
import { authCallbackComponent } from './pages/auth-callback.component';
import { dashboardComponent } from './pages/dashboard.component';
import { homeComponent } from './pages/home.component';
import { profileComponent } from './pages/profile.component';
import { authGuard } from './shared/auth.guard';

export const routes: Routes = [
  { path: '', component: homeComponent },
  { path: 'auth/callback', component: authCallbackComponent },
  { path: 'dashboard', component: dashboardComponent, canActivate: [authGuard] },
  { path: 'profile', component: profileComponent, canActivate: [authGuard] },
  { path: 'api-test', component: apiTestComponent, canActivate: [authGuard] },
  { path: '**', redirectTo: '' },
];
