# repit — фитнес-трекер (Angular + ASP.NET Core 8 + PostgreSQL 16)

Проект лабораторной работы №4: SPA-приложение **repit** на Angular 17 (MVVM) и REST API на **ASP.NET Core 8** (архитектура **DDD**) с хранением данных в **PostgreSQL 16**. Пользователи и продукты работают через **EF Core 8** (`Npgsql.EntityFrameworkCore.PostgreSQL`), упражнения — через raw SQL / ADO.NET (**Npgsql**). Схема БД приведена к 3НФ.

```
.
├── backend/                       # .NET 8 Web API
│   ├── db/                        # SQL-скрипты инициализации БД (3НФ)
│   │   ├── 01_create_database.sql # создание БД repit (идемпотентно)
│   │   ├── 02_schema.sql          # таблицы users, products, exercises + ограничения/индексы
│   │   ├── 03_seed_demo.sql       # демо-данные (SQL, без EF HasData)
│   │   ├── 99_drop_all.sql        # откат: удаление таблиц (и БД — опционально)
│   │   └── er-diagram.mmd         # ER-диаграмма (Mermaid)
│   ├── src/
│   │   ├── Repit.Domain/          # сущности, value objects, интерфейсы, доменные сервисы
│   │   ├── Repit.Infrastructure/  # EF Core DbContext и репозитории, raw SQL Npgsql-репозиторий
│   │   └── Repit.Presentation/    # контроллеры, DTO, валидация, middleware, Swagger
│   ├── tests/Repit.Tests/         # xUnit + NSubstitute (15 тестов)
│   └── Repit.sln
├── frontend/                      # Angular 17 SPA
│   └── src/app/                   # модели, сервисы (HttpClient), ViewModel, представления
├── docker-compose.yml             # PostgreSQL 16 для локального запуска
└── README.md
```

## Требования

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- **PostgreSQL 16** (локально или через Docker + Docker Compose)
- [Node.js 18+](https://nodejs.org/) и npm
- Angular CLI не обязателен — используется локальная версия из `node_modules`

## База данных PostgreSQL

### Вариант 1. Docker Compose (рекомендуется)

`docker-compose.yml` поднимает `postgres:16-alpine` с базой `repit`, пользователем `postgres` / паролем `postgres`, портом `5432`, томом `repit-pgdata` и ICU-локалью `ru-RU` для корректной сортировки кириллицы.

```bash
docker compose up -d
docker compose ps          # дождитесь статуса healthy
docker compose exec postgres psql -U postgres -d repit -c '\dt'
```

При первом старте контейнера SQL-скрипты `backend/db/01_create_database.sql`, `02_schema.sql`, `03_seed_demo.sql` монтируются в `/docker-entrypoint-initdb.d` и выполняются автоматически. `99_drop_all.sql` в автозапуск не входит.

Полный сброс окружения (удаляет том с данными и пересоздаёт БД при следующем старте):

```bash
docker compose down -v
docker compose up -d
```

### Вариант 2. Локальный PostgreSQL 16 (вручную)

```bash
# 1. Создать БД repit (подключение к серверу/БД postgres)
psql -h localhost -U postgres -d postgres -f backend/db/01_create_database.sql

# 2. Создать схему в БД repit
psql -h localhost -U postgres -d repit -f backend/db/02_schema.sql

# 3. Загрузить демо-данные (5 пользователей, 5 продуктов, 4 упражнения)
psql -h localhost -U postgres -d repit -f backend/db/03_seed_demo.sql
```

Проверка:

```bash
psql -h localhost -U postgres -d repit -c '\dt'
psql -h localhost -U postgres -d repit -c 'SELECT count(*) FROM users;'
```

Скрипт `backend/db/99_drop_all.sql` удаляет таблицы `exercises`, `products`, `users` (удаление самой БД закомментировано и выполняется отдельно подключением к `postgres`). Используйте его только для полного сброса.

Схема БД в 3НФ: `users` (PK `id`, уникальный `email`), `products` (PK `id`, `price NUMERIC(18,2)`), `exercises` (PK `id`, FK `user_id → users.id ON DELETE CASCADE`). Enum-значения (`role`, `category`) хранятся как `INTEGER`; `created_at` и `completed_at` — `TIMESTAMPTZ` (UTC).

### Строка подключения и секреты

В `appsettings.json` хранится только placeholder:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=repit;Username=postgres;Password=placeholder"
}
```

Реальная строка подключения задаётся через user-secrets (не коммитится в репозиторий):

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=repit;Username=postgres;Password=postgres" --project src/Repit.Presentation
```

В Production можно переопределить переменной окружения `ConnectionStrings__DefaultConnection`.

## Запуск бэкенда

```bash
cd backend
dotnet restore
dotnet run --project src/Repit.Presentation
```

API будет доступно на **http://localhost:5000**, Swagger UI — **http://localhost:5000/swagger**, JSON спецификация — `/swagger/v1/swagger.json`.

Порт задан в `appsettings.json` (`Urls`) и `Properties/launchSettings.json`.

### Тесты

```bash
cd backend
dotnet test
```

15 тестов xUnit + NSubstitute покрывают доменные сервисы (`ExerciseDomainService`, `UserDomainService`) и контроллеры (`UsersController`, `ExercisesController`). Репозитории в тестах подменяются через NSubstitute, поэтому для запуска тестов PostgreSQL не требуется.

## Персистентность (ЛР4)

- **`RepitDbContext`** (`Repit.Infrastructure/Persistence/Ef/RepitDbContext.cs`) — EF Core 8 + Npgsql, конфигурация через Fluent API в `OnModelCreating`: имена таблиц/колонок в snake_case, `NUMERIC(18,2)` для цены, `TIMESTAMPTZ` для дат, конвертация enum в `int`, уникальный индекс по `email`, связь `User` 1–* `Exercise` с `ON DELETE CASCADE`.
- **`EfUserRepository`**, **`EfProductRepository`** (`Repositories/Ef/`) — EF Core-реализации: LINQ, `AsNoTracking`, `ToListAsync`, `FirstOrDefaultAsync`, `CountAsync`, `AnyAsync` (проверка уникальности email), `SaveChangesAsync`.
- **`NpgsqlExerciseRepository`** (`Repositories/Postgres/`) — raw SQL через ADO.NET (`NpgsqlDataSource`, `NpgsqlConnection`, `NpgsqlCommand`, `NpgsqlDataReader`), параметризованные запросы, `INSERT ... RETURNING id`, `COUNT` + `LIMIT/OFFSET` для пагинации и поиск через `LOWER(...) LIKE @term`. Без LINQ/EF.
- **`StorageServiceCollectionExtensions.AddRepitStorage`** (`Persistence/`) — регистрирует `NpgsqlDataSource` (singleton), `RepitDbContext` и репозитории; вызывается в `Program.cs`.
- Mock-реализации (`InMemoryDataStore`, `MockUserRepository`, `MockProductRepository`, `MockExerciseRepository`) удалены.
- Демо-данные загружаются SQL-скриптом `03_seed_demo.sql` (не через `HasData`).
- Аутентификация в приложении пока не реализована, поэтому упражнения, созданные через API без указания владельца, привязываются к текущему пользователю с `id = 1` (есть в seed-данных). При удалении пользователя его упражнения удаляются каскадно.

### ER-диаграмма

Исходник: `backend/db/er-diagram.mmd`.

```mermaid
erDiagram
    users ||--o{ exercises : "владеет"
    users {
        serial id PK
        varchar first_name
        varchar last_name
        varchar email UK
        int role
        timestamptz created_at
        boolean is_active
    }
    products {
        serial id PK
        varchar name
        text description
        numeric price
        int category
        boolean in_stock
        timestamptz created_at
    }
    exercises {
        serial id PK
        int user_id FK
        varchar name
        text description
        int sets
        int reps
        int weight
        int duration
        boolean is_completed
        timestamptz completed_at
    }
```

## Запуск фронтенда

```bash
cd frontend
npm install
npm start
```

Приложение откроется на **http://localhost:4200**. Адрес API задаётся в `src/environments/environment.ts` и `environment.development.ts` (`apiUrl: 'http://localhost:5000/api'`).

> Бэкенд и PostgreSQL должны быть запущены до открытия фронтенда: все сервисы работают через `HttpClient` без mock-данных.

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
- Поиск (`search`) возвращает плоский список найденных элементов (`ApiResponse<IReadOnlyList<T>>`), запрос без `search` — страницу (`ApiResponse<PaginatedResponse<T>>`).

## Архитектура бэкенда (DDD)

- **Domain** — сущности `User` (с навигационной коллекцией `Exercises`), `Product`, `Exercise` (с `UserId` и навигацией `User`), value objects `Email`, `Money`, перечисления, интерфейсы репозиториев, доменные сервисы `UserDomainService` (проверка email/уникальности) и `ExerciseDomainService` (`toggleComplete`).
- **Infrastructure** — `RepitDbContext` и EF-репозитории пользователей/продуктов, raw SQL Npgsql-репозиторий упражнений, DI-расширение `AddRepitStorage`.
- **Presentation** — контроллеры (только CRUD), DTO, валидаторы, маппинг, middleware, DI, Swagger, CORS.

## Фронтенд (MVVM)

- `models/` — интерфейсы `IUser`, `IProduct`, `IExercise`, `IApiResponse`, `IPaginatedResponse`.
- `services/` — `UserService`, `ProductService`, `ExerciseService` на `HttpClient`; `BaseApiService` содержит общий `handleError`.
- `viewmodels/` — `ExerciseListViewModel`, `ProfileViewModel`, `CurrentUserViewModel` (общий кэш текущего пользователя для сайдбара, приветствия и профиля).
- `views/` — `DashboardViewComponent` (спиннер загрузки, ошибки, CRUD упражнений, динамический прогресс тренировки) и `ProfileViewComponent` (загрузка пользователя с ID = 1, спиннер).
