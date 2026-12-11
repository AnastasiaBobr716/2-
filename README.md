# repit — фитнес-трекер (Angular + ASP.NET Core)

Проект лабораторной работы №3: SPA-приложение **repit** на Angular 17 (MVVM) и REST API на **ASP.NET Core 8** с архитектурой **DDD**.

```
.
├── backend/                  # .NET 8 Web API
│   ├── src/
│   │   ├── Repit.Domain/         # сущности, value objects, интерфейсы, доменные сервисы
│   │   ├── Repit.Infrastructure/ # in-memory mock-репозитории
│   │   └── Repit.Presentation/   # контроллеры, DTO, валидация, middleware, Swagger
│   ├── tests/Repit.Tests/        # xUnit + NSubstitute
│   └── Repit.sln
├── frontend/                 # Angular 17 SPA
│   └── src/app/                  # модели, сервисы (HttpClient), ViewModel, представления
└── README.md
```

## Требования

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) и npm
- Angular CLI не обязателен — используется локальная версия из `node_modules`

## Запуск бэкенда

```bash
cd backend
dotnet restore
dotnet run --project src/Repit.Presentation
```

API будет доступно на **http://localhost:5000**, Swagger UI — **http://localhost:5000/swagger**.

Порт задан в `appsettings.json` (`Urls`) и `Properties/launchSettings.json`.

### Секреты

Проект использует user-secrets для локальных секретов:

```bash
cd backend
dotnet user-secrets init --project src/Repit.Presentation
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "placeholder" --project src/Repit.Presentation
```

### Тесты

```bash
cd backend
dotnet test
```

Покрыты доменные сервисы (`ExerciseDomainService`, `UserDomainService`) и контроллеры (`UsersController`, `ExercisesController`) — 15 тестов.

## Запуск фронтенда

```bash
cd frontend
npm install
npm start
```

Приложение откроется на **http://localhost:4200**. Адрес API задаётся в `src/environments/environment.ts` и `environment.development.ts` (`apiUrl: 'http://localhost:5000/api'`).

> Бэкенд должен быть запущен до открытия фронтенда: все сервисы работают через `HttpClient` без mock-данных.

## API

Все ответы обёрнуты в `ApiResponse<T>`:

```json
{
  "data": { },
  "success": true,
  "message": "Сообщение",
  "timestamp": "2026-12-11T00:00:00Z"
}
```

Ошибки возвращаются с `success: false`, `data: null` и HTTP-кодом 400/404/500.

| Метод | Маршрут | Описание |
|-------|---------|----------|
| GET | `/api/users?page=1&pageSize=10&search=` | Список / поиск пользователей |
| GET | `/api/users/{id}` | Пользователь по ID |
| POST | `/api/users` | Создать пользователя (201 + `Location`) |
| PUT | `/api/users/{id}` | Обновить пользователя |
| DELETE | `/api/users/{id}` | Удалить пользователя (200, `ApiResponse<bool>`) |
| GET | `/api/products?page=1&pageSize=10&search=` | Список / поиск продуктов |
| GET | `/api/products/{id}` | Продукт по ID |
| POST | `/api/products` | Создать продукт |
| PUT | `/api/products/{id}` | Обновить продукт |
| DELETE | `/api/products/{id}` | Удалить продукт |
| GET | `/api/exercises?page=1&pageSize=10&search=` | Список / поиск упражнений |
| GET | `/api/exercises/{id}` | Упражнение по ID |
| POST | `/api/exercises` | Создать упражнение |
| PUT | `/api/exercises/{id}` | Обновить упражнение |
| PATCH | `/api/exercises/{id}/toggle-complete` | Переключить статус выполнения |
| DELETE | `/api/exercises/{id}` | Удалить упражнение |

Дополнительно:

- JSON в **camelCase**, enum'ы сериализуются **строками** (`"Admin"`, `"Electronics"`).
- Swagger содержит XML-комментарии ко всем DTO и методам.
- CORS разрешён для `http://localhost:4200`.
- Работают два middleware: `ExceptionHandlingMiddleware` и `RequestLoggingMiddleware`.
- Валидация DTO — FluentValidation + DataAnnotations.

## Архитектура бэкенда (DDD)

- **Domain** — сущности `User`, `Product`, `Exercise`, value objects `Email`, `Money`, перечисления, интерфейсы репозиториев, доменные сервисы `UserDomainService` (проверка email/уникальности) и `ExerciseDomainService` (`toggleComplete`).
- **Infrastructure** — потокобезопасные (`lock`) mock-репозитории `MockUserRepository`, `MockProductRepository`, `MockExerciseRepository` с предзаполненными данными. Реальная БД не используется.
- **Presentation** — контроллеры (только CRUD), DTO, валидаторы, маппинг, middleware, DI, Swagger, CORS.

## Фронтенд (MVVM)

- `models/` — интерфейсы `IUser`, `IProduct`, `IExercise`, `IApiResponse`, `IPaginatedResponse`.
- `services/` — `UserService`, `ProductService`, `ExerciseService` на `HttpClient`; `BaseApiService` содержит общий `handleError`.
- `viewmodels/` — `ExerciseListViewModel`, `ProfileViewModel`, `CurrentUserViewModel` (общий кэш текущего пользователя для сайдбара, приветствия и профиля).
- `views/` — `DashboardViewComponent` (спиннер загрузки, ошибки, CRUD упражнений, динамический прогресс тренировки) и `ProfileViewComponent` (загрузка пользователя с ID = 1, спиннер).
