# repit — фитнес-трекер (Angular + ASP.NET Core 8 + PostgreSQL 16)

Продолжение проекта лабораторных работ **repit**: SPA на Angular 17 (MVVM), REST API на **ASP.NET Core 8** (DDD) и **PostgreSQL 16**. Пользователи и продукты работают через **EF Core 8** (`Npgsql.EntityFrameworkCore.PostgreSQL`), упражнения — через raw SQL / ADO.NET (**Npgsql**). В лабораторной работе №6 расширено автоматическое тестирование авторизации, добавленной в лабораторной работе №5.

В лабораторной работе №5 добавлена **подсистема авторизации**: хеширование паролей **PBKDF2-SHA256** (100000 итераций, 16-байтная соль, 32-байтный хеш, Base64), **JWT** в **HttpOnly-cookie** `access_token`, ролевая защита эндпоинтов (`[Authorize]` / `[AllowAnonymous]`) и клиентская часть (страница входа, `AuthService`, интерцептор, `authGuard`).

```
.
├── backend/                       # .NET 8 Web API
│   ├── db/                        # SQL-скрипты инициализации БД (3НФ)
│   │   ├── 01_create_database.sql # создание БД repit (идемпотентно, ICU-локаль ru-RU)
│   │   ├── 02_schema.sql          # таблицы users, products, exercises + ограничения/индексы
│   │   ├── 03_seed_demo.sql       # демо-данные (SQL, без EF HasData)
│   │   ├── 04_auth_schema.sql     # ЛР5: password_hash/password_salt + демо-админ
│   │   ├── 99_drop_all.sql        # откат: удаление таблиц (и БД — опционально)
│   │   └── er-diagram.mmd         # ER-диаграмма (Mermaid)
│   ├── src/
│   │   ├── Repit.Domain/          # сущности, value objects, интерфейсы, доменные сервисы
│   │   ├── Repit.Infrastructure/  # EF Core DbContext и репозитории, raw SQL Npgsql, Auth (PBKDF2/JWT)
│   │   └── Repit.Presentation/    # контроллеры, DTO, валидация, middleware, Swagger
│   ├── tests/Repit.Tests/         # xUnit + NSubstitute (49 тестов, включая Auth)
│   └── Repit.sln
├── frontend/                      # Angular 17 SPA
│   └── src/app/                   # модели, сервисы (HttpClient), ViewModel, представления, auth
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

При первом старте контейнера SQL-скрипты `backend/db/01_create_database.sql`, `02_schema.sql`, `03_seed_demo.sql`, `04_auth_schema.sql` монтируются в `/docker-entrypoint-initdb.d` и выполняются автоматически. `99_drop_all.sql` в автозапуск не входит.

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

# 4. ЛР5: добавить колонки паролей и демо-админа admin@repit.local / admin123
psql -h localhost -U postgres -d repit -f backend/db/04_auth_schema.sql
```

Скрипт `04_auth_schema.sql` идемпотентен (`ADD COLUMN IF NOT EXISTS`, `ON CONFLICT ... DO UPDATE ... WHERE users.password_hash IS NULL`): он добавляет nullable-колонки `password_hash` и `password_salt` (Base64), создаёт администратора `admin@repit.local` (id = 100, роль `Admin`) с PBKDF2-хешем пароля `admin123` и синхронизирует последовательность `SERIAL`. Демо-пользователи из `03_seed_demo.sql` (id 1–5) остаются без пароля (`NULL`) и войти под ними нельзя.

Проверка:

```bash
psql -h localhost -U postgres -d repit -c '\dt'
psql -h localhost -U postgres -d repit -c 'SELECT count(*) FROM users;'
psql -h localhost -U postgres -d repit -c 'SELECT id, email, role FROM users WHERE email = ''admin@repit.local'';'
```

Скрипт `backend/db/99_drop_all.sql` удаляет таблицы `exercises`, `products`, `users` (удаление самой БД закомментировано и выполняется отдельно подключением к `postgres`). Используйте его только для полного сброса.

Схема БД в 3НФ: `users` (PK `id`, уникальный `email`, `password_hash`, `password_salt`), `products` (PK `id`, `price NUMERIC(18,2)`), `exercises` (PK `id`, FK `user_id → users.id ON DELETE CASCADE`). Enum-значения (`role`, `category`) хранятся как `INTEGER`; `created_at` и `completed_at` — `TIMESTAMPTZ` (UTC). Добавление `password_hash`/`password_salt` не нарушает 3НФ: они зависят только от PK `users`.

### Строка подключения и секреты

В `appsettings.json` хранятся только placeholder для строки подключения и несекретные параметры JWT (`Issuer`, `Audience`, `ExpiryMinutes`):

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=repit;Username=postgres;Password=placeholder"
},
"Jwt": {
  "Issuer": "repit-api",
  "Audience": "repit-web",
  "ExpiryMinutes": 60
}
```

Реальная строка подключения и секрет подписи JWT (`Jwt:SecretKey`, минимум 32 случайных символа) задаются через user-secrets (не коммитятся в репозиторий):

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=repit;Username=postgres;Password=postgres" --project src/Repit.Presentation
dotnet user-secrets set "Jwt:SecretKey" "<минимум 32 случайных символа>" --project src/Repit.Presentation
```

Сгенерировать случайный секрет в PowerShell:

```powershell
[Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Maximum 256 } | ForEach-Object { [byte]$_ }))
```

В Production значения переопределяются переменными окружения `ConnectionStrings__DefaultConnection` и `Jwt__SecretKey`.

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

49 тестов xUnit + NSubstitute покрывают доменные сервисы, контроллеры и авторизацию. Добавленные тесты Auth проверяют PBKDF2-хеширование и его границы, сценарии входа, подпись и claims JWT, флаги cookie для разных окружений, выход и получение текущего пользователя. Репозитории и сервисы в тестах подменяются через NSubstitute, поэтому PostgreSQL для запуска не требуется.

## Авторизация (ЛР5)

- **Хеширование паролей** — `PasswordHasher` (`Repit.Infrastructure/Auth/`): PBKDF2-SHA256 (`Rfc2898DeriveBytes.Pbkdf2`), 100000 итераций, случайная 16-байтная соль (`RandomNumberGenerator.GetBytes`), 32-байтный хеш, Base64; проверка через `CryptographicOperations.FixedTimeEquals`. Реализует `IPasswordHasher` из Domain.
- **JWT** — `JwtTokenService` (`Repit.Infrastructure/Auth/`): claims `sub`, `email`, `name`, `role`, `jti`; HMAC-SHA256, срок жизни `Jwt:ExpiryMinutes` (60 минут), `JwtSettings` (`Repit.Infrastructure/Configuration/`). Секрет `Jwt:SecretKey` — только в user-secrets.
- **Аутентификация** — `AuthService` проверяет пользователя по email (`IUserRepository.GetByEmailAsync`), активность, наличие хеша/соли и пароль; `SetPasswordAsync` хеширует и сохраняет новый пароль. `CurrentUserService` читает `UserId` и `Role` из claims (`HttpContext.User`).
- **Cookie** — `POST /api/auth/login` устанавливает `access_token` с `HttpOnly = true`, `SameSite = Lax`, `Secure = !IsDevelopment()`, сроком жизни JWT. JavaScript не имеет доступа к токену.
- **JwtBearer** — `Program.cs` настраивает `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)` с `TokenValidationParameters` из `JwtTokenService` и событием `OnMessageReceived`, извлекающим токен из cookie `access_token`. В pipeline: `UseCors("Frontend")` (с `AllowCredentials()`) → `UseAuthentication()` → `UseAuthorization()` → `MapControllers()`.
- **Защита эндпоинтов**:
  - `GET`-методы `UsersController`, `ProductsController`, `ExercisesController` — `[AllowAnonymous]` (публичны);
  - `POST`/`PUT`/`DELETE` пользователей — `[Authorize(Roles = "Admin")]`;
  - `POST`/`PUT`/`DELETE` продуктов и `POST`/`PUT`/`PATCH`/`DELETE` упражнений — `[Authorize]` (любая аутентифицированная роль);
  - `AuthController`: `login`, `logout` — `[AllowAnonymous]`, `me` — `[Authorize]`.
- **Владелец упражнений** — `ExercisesController` берёт `UserId` из `ICurrentUserService` при создании и сохраняет `existing.UserId` при обновлении. Хак `DefaultUserId = 1` из `NpgsqlExerciseRepository` удалён.
- **Роли** — enum `UserRole` (`Admin = 0`, `User = 1`, `Manager = 2`, `Guest = 3`); роль `Admin` требуется для управления пользователями.
- **Демо-доступ** — `admin@repit.local` / `admin123` (из `04_auth_schema.sql`).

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

Ошибки возвращаются с `success: false`, `data: null` и HTTP-кодом 400/401/403/404/500.

| Метод | Маршрут | Доступ | Описание |
|-------|---------|--------|----------|
| POST | `/api/auth/login` | публичный | Вход по `{email, password}`, ставит HttpOnly-cookie `access_token` |
| POST | `/api/auth/logout` | публичный | Очищает cookie `access_token` |
| GET | `/api/auth/me` | `[Authorize]` | Профиль текущего пользователя из claims |
| GET | `/api/users?page=1&pageSize=10&search=` | публичный | Список / поиск пользователей |
| GET | `/api/users/{id}` | публичный | Пользователь по ID |
| POST | `/api/users` | Admin | Создать пользователя (201 + `Location`) |
| PUT | `/api/users/{id}` | Admin | Обновить пользователя |
| DELETE | `/api/users/{id}` | Admin | Удалить пользователя (200, `ApiResponse<bool>`) |
| GET | `/api/products?page=1&pageSize=10&search=` | публичный | Список / поиск продуктов |
| GET | `/api/products/{id}` | публичный | Продукт по ID |
| POST | `/api/products` | `[Authorize]` | Создать продукт |
| PUT | `/api/products/{id}` | `[Authorize]` | Обновить продукт |
| DELETE | `/api/products/{id}` | `[Authorize]` | Удалить продукт |
| GET | `/api/exercises?page=1&pageSize=10&search=` | публичный | Список / поиск упражнений |
| GET | `/api/exercises/{id}` | публичный | Упражнение по ID |
| POST | `/api/exercises` | `[Authorize]` | Создать упражнение (`user_id` из JWT) |
| PUT | `/api/exercises/{id}` | `[Authorize]` | Обновить упражнение |
| PATCH | `/api/exercises/{id}/toggle-complete` | `[Authorize]` | Переключить статус выполнения |
| DELETE | `/api/exercises/{id}` | `[Authorize]` | Удалить упражнение |

Дополнительно:

- JSON в **camelCase**, enum'ы сериализуются **строками** (`"Admin"`, `"Electronics"`).
- Swagger содержит XML-комментарии ко всем DTO и методам и кнопку **Authorize** (JWT Bearer); в реальной работе токен передаётся в HttpOnly-cookie `access_token`.
- CORS разрешён для `http://localhost:4200` с `AllowCredentials()` (обязательно для cookie).
- Работают два middleware: `ExceptionHandlingMiddleware` и `RequestLoggingMiddleware`.
- Валидация DTO — FluentValidation + DataAnnotations (включая `LoginDtoValidator`).
- Поиск (`search`) возвращает плоский список найденных элементов (`ApiResponse<IReadOnlyList<T>>`), запрос без `search` — страницу (`ApiResponse<PaginatedResponse<T>>`).

Пример проверки авторизации через curl:

```bash
# вход: сохранить cookie
curl -i -c cookies.txt -H "Content-Type: application/json" \
  -d '{"email":"admin@repit.local","password":"admin123"}' \
  http://localhost:5000/api/auth/login

# защищённый запрос с cookie
curl -b cookies.txt http://localhost:5000/api/auth/me
curl -b cookies.txt -H "Content-Type: application/json" \
  -d '{"name":"Планка","description":"Статическое упражнение","sets":3,"reps":1}' \
  http://localhost:5000/api/exercises

# запрос без cookie к защищённому методу → 401
curl -i -H "Content-Type: application/json" \
  -d '{"name":"Планка","description":"Статическое упражнение","sets":3,"reps":1}' \
  http://localhost:5000/api/exercises
```

## Персистентность (ЛР4)

- **`RepitDbContext`** (`Repit.Infrastructure/Persistence/Ef/RepitDbContext.cs`) — EF Core 8 + Npgsql, конфигурация через Fluent API в `OnModelCreating`: имена таблиц/колонок в snake_case, `NUMERIC(18,2)` для цены, `TIMESTAMPTZ` для дат, конвертация enum в `int`, уникальный индекс по `email`, маппинг `password_hash`/`password_salt`, связь `User` 1–* `Exercise` с `ON DELETE CASCADE`.
- **`EfUserRepository`**, **`EfProductRepository`** (`Repositories/Ef/`) — EF Core-реализации: LINQ, `AsNoTracking`, `ToListAsync`, `FirstOrDefaultAsync` (включая `GetByEmailAsync`), `CountAsync`, `AnyAsync` (проверка уникальности email), `SaveChangesAsync`.
- **`NpgsqlExerciseRepository`** (`Repositories/Postgres/`) — raw SQL через ADO.NET (`NpgsqlDataSource`, `NpgsqlConnection`, `NpgsqlCommand`, `NpgsqlDataReader`), параметризованные запросы, `INSERT ... RETURNING id`, `COUNT` + `LIMIT/OFFSET` для пагинации и поиск через `LOWER(...) LIKE @term`. Без LINQ/EF. `DefaultUserId` удалён.
- **`StorageServiceCollectionExtensions.AddRepitStorage`** (`Persistence/`) — регистрирует `NpgsqlDataSource` (singleton), `RepitDbContext`, репозитории, а также `JwtSettings`, `JwtTokenService` (singleton), `IPasswordHasher`, `IAuthService`, `IHttpContextAccessor`, `ICurrentUserService`; вызывается в `Program.cs`.
- Mock-реализации (`InMemoryDataStore`, `MockUserRepository`, `MockProductRepository`, `MockExerciseRepository`) удалены.
- Демо-данные загружаются SQL-скриптами `03_seed_demo.sql` и `04_auth_schema.sql` (не через `HasData`).
- При удалении пользователя его упражнения удаляются каскадно (`ON DELETE CASCADE`).

### ER-диаграмма (после ЛР5)

Исходник: `backend/db/er-diagram.mmd`. Таблица `users` расширена nullable-колонками `password_hash` и `password_salt`.

```mermaid
erDiagram
    users ||--o{ exercises : "владеет"
    users {
        serial id PK
        varchar first_name
        varchar last_name
        varchar email UK
        text password_hash "NULL=new"
        text password_salt "NULL=new"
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

### Авторизация на фронтенде

- `src/app/services/auth.service.ts` — `AuthService`: сигналы `isLoggedIn`, `currentUser`, `role`; методы `login(email, password)`, `logout()`, `refreshMe()`; все запросы с `withCredentials: true`. Токен в JavaScript не хранится — только HttpOnly-cookie.
- `src/app/interceptors/auth.interceptor.ts` — функциональный интерцептор: добавляет `withCredentials: true` ко всем запросам и при `401` сбрасывает состояние и перенаправляет на `/login`.
- `src/app/views/login/login-view.component.ts` — standalone-страница входа (форма email + пароль), при успехе редирект на `/dashboard`.
- `src/app/guards/auth.guard.ts` — `authGuard` защищает маршруты `/dashboard` и `/profile`, перенаправляя незалогиненных на `/login`.
- `src/app/app.config.ts` — `provideHttpClient(withFetch(), withInterceptors([authInterceptor]))`; `src/app/app.routes.ts` — маршрут `/login` и `authGuard` для защищённых страниц.

## Архитектура бэкенда (DDD)

- **Domain** — сущности `User` (с `PasswordHash`, `PasswordSalt` и навигационной коллекцией `Exercises`), `Product`, `Exercise` (с `UserId` и навигацией `User`), value objects `Email`, `Money`, перечисления, интерфейсы репозиториев и `IPasswordHasher`, `IAuthService`, `ICurrentUserService`, доменные сервисы `UserDomainService` (проверка email/уникальности) и `ExerciseDomainService` (`toggleComplete`).
- **Infrastructure** — `RepitDbContext` и EF-репозитории пользователей/продуктов, raw SQL Npgsql-репозиторий упражнений, `PasswordHasher`, `JwtTokenService`, `AuthService`, `CurrentUserService`, `JwtSettings`, DI-расширение `AddRepitStorage`.
- **Presentation** — контроллеры (`Users`, `Products`, `Exercises`, `Auth`), DTO (включая `LoginDto`), валидаторы, маппинг, middleware, DI, Swagger, CORS, JWT-аутентификация.

## Фронтенд (MVVM)

- `models/` — интерфейсы `IUser`, `IProduct`, `IExercise`, `IApiResponse`, `IPaginatedResponse`.
- `services/` — `UserService`, `ProductService`, `ExerciseService`, `AuthService` на `HttpClient`; `BaseApiService` содержит общий `handleError`.
- `interceptors/`, `guards/` — `authInterceptor` (`withCredentials` + обработка 401) и `authGuard`.
- `viewmodels/` — `ExerciseListViewModel`, `ProfileViewModel`, `CurrentUserViewModel` (общий кэш текущего пользователя для сайдбара, приветствия и профиля).
- `views/` — `LoginViewComponent` (форма входа), `DashboardViewComponent` (спиннер загрузки, ошибки, CRUD упражнений, динамический прогресс тренировки) и `ProfileViewComponent` (загрузка пользователя с ID = 1, спиннер).
