-- 04_auth_schema.sql
-- Расширение схемы для лабораторной работы №5: хеширование паролей.
-- Выполнять после скрипта 02_schema.sql и 03_seed_demo.sql внутри БД repit.
-- Идемпотентен: повторный запуск не вызывает ошибок (ADD COLUMN IF NOT EXISTS).

BEGIN;

-- Добавление колонок для хранения хешированного пароля.
-- password_hash и password_salt хранятся в Base64. NULL = пользователь не может залогиниться.
ALTER TABLE users ADD COLUMN IF NOT EXISTS password_hash TEXT NULL;
ALTER TABLE users ADD COLUMN IF NOT EXISTS password_salt TEXT NULL;

COMMENT ON COLUMN users.password_hash IS 'PBKDF2-SHA256 хеш пароля (Base64, 32 байта). NULL = логин запрещён.';
COMMENT ON COLUMN users.password_salt IS 'Соль PBKDF2 (Base64, 16 байт). NULL = логин запрещён.';

-- Демо-админ с паролем 'admin123'.
-- Хеш и соль вычислены через PBKDF2-SHA256, 100000 итераций, 16-байтная соль, 32-байтный вывод.
-- Если пользователь admin@repit.local отсутствует — он создаётся.
-- Если существует, но без пароля — пароль устанавливается.
-- При замене демо-пароля перегенерируйте значения через PasswordHasher.HashPassword("новый_пароль").
INSERT INTO users (id, first_name, last_name, email, role, created_at, is_active, password_hash, password_salt)
VALUES (
    100,
    'Админ',
    'Системы',
    'admin@repit.local',
    0,                                       -- Admin
    NOW(),
    TRUE,
    'HNJ/VCEZK82+l59GFf4Vt00J3GZye80ZN8e5wnc22pQ=',  -- PBKDF2-SHA256('admin123', salt, 100000)
    'nyqyKV4TwPL1CQi1ZMSu3A=='                       -- соль (16 байт, Base64)
)
ON CONFLICT (email) DO UPDATE
SET password_hash = EXCLUDED.password_hash,
    password_salt = EXCLUDED.password_salt
WHERE users.password_hash IS NULL;

-- Синхронизация последовательности SERIAL.
SELECT setval(pg_get_serial_sequence('users', 'id'),
              GREATEST((SELECT MAX(id) FROM users), 100));

COMMIT;
