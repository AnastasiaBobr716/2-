# Проверки PostgreSQL

Интеграционный тест использует настоящий PostgreSQL 16 через Npgsql и RepitDbContext.
Он проверяет сохранение и чтение пользователей и продуктов, а также ограничение уникальности email.
Отдельный тест проверяет EF-модель и уникальный индекс.

Для локального запуска задайте TEST_DATABASE_CONNECTION со строкой подключения
к отдельной тестовой базе с именем repit_test, затем выполните:

```bash
dotnet test backend/Repit.sln --configuration Release
```

Не указывайте рабочую базу: тест проверяет имя БД и работает только с repit_test.
В GitHub Actions пароль передаётся из Secret TEST_DB_PASSWORD; его нужно добавить в
Settings → Secrets and variables → Actions → New repository secret.
