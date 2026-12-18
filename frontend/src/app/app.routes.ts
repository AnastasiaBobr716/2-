import { Routes } from '@angular/router';
import { LoginViewComponent } from './views/login/login-view.component';
import { DashboardViewComponent } from './views/dashboard/dashboard-view.component';
import { ProfileViewComponent } from './views/profile/profile-view.component';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'login',
    component: LoginViewComponent,
    title: 'Вход — repit'
  },
  {
    path: 'dashboard',
    component: DashboardViewComponent,
    title: 'Сегодня — repit',
    canActivate: [authGuard]
  },
  {
    path: 'profile',
    component: ProfileViewComponent,
    title: 'Профиль — repit',
    canActivate: [authGuard]
  },
  {
    path: '**',
    redirectTo: '/dashboard'
  }
];
