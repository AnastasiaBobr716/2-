import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { routes } from './app.routes';

// Центральная конфигурация подключает маршрутизацию и HTTP-клиент ко всему приложению.
export const appConfig: ApplicationConfig = {
  providers: [
    // Позволяет Angular выбирать страницу по адресу браузера.
    provideRouter(routes),
    // Даёт сервисам возможность выполнять HTTP-запросы.
    provideHttpClient()
  ]
};
