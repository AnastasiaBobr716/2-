-- 01_create_database.sql
-- Создание базы данных repit.
-- Выполнять подключением к серверу PostgreSQL (например, к БД postgres).
-- Скрипт идемпотентен: при автозапуске в docker-compose БД repit уже создана
-- переменной POSTGRES_DB, поэтому повторное создание пропускается без ошибки.
-- Для корректной работы LOWER()/LIKE с кириллицей БД создаётся с русской
-- ICU-локалью ru-RU (при наличии ICU) либо с локалью ru_RU.UTF-8.

SELECT CASE
           WHEN EXISTS (SELECT 1 FROM pg_collation WHERE collname = 'ru-RU-x-icu')
               THEN 'CREATE DATABASE repit WITH ENCODING ''UTF8'' LOCALE_PROVIDER icu ICU_LOCALE ''ru-RU'' TEMPLATE template0'
           ELSE 'CREATE DATABASE repit WITH ENCODING ''UTF8'' LC_COLLATE ''ru_RU.UTF-8'' LC_CTYPE ''ru_RU.UTF-8'' TEMPLATE template0'
       END
WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'repit')\gexec

-- Пользователь приложения (необязательно; для локальной разработки можно
-- использовать суперпользователя postgres).
-- CREATE USER repit_app WITH PASSWORD 'repit_app_pass';
-- GRANT ALL PRIVILEGES ON DATABASE repit TO repit_app;

-- Для последующих скриптов подключитесь к созданной БД:
--   psql -h localhost -U postgres -d repit -f 02_schema.sql
--   psql -h localhost -U postgres -d repit -f 03_seed_demo.sql
