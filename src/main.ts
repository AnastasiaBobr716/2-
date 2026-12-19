import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';

// Запускает standalone-приложение с корневым компонентом и общей конфигурацией.
bootstrapApplication(AppComponent, appConfig)
  // Ошибка запуска не скрывается: она выводится в консоль разработчика.
  .catch((err) => console.error(err));
