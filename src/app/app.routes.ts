import { Routes } from '@angular/router';
import { DashboardViewComponent } from './views/dashboard/dashboard-view.component';
import { ProfileViewComponent } from './views/profile/profile-view.component';

// Сопоставляет URL приложения с компонентами страниц.
export const routes: Routes = [
  {
    // При открытии корня сразу показываем главную страницу.
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },
  {
    // Главная панель с тренировками.
    path: 'dashboard',
    component: DashboardViewComponent,
    title: 'Сегодня — repit'
  },
  {
    // Страница личного профиля.
    path: 'profile',
    component: ProfileViewComponent,
    title: 'Профиль — repit'
  },
  {
    // Неизвестные адреса возвращают пользователя на главную панель.
    path: '**',
    redirectTo: 'dashboard'
  }
];
