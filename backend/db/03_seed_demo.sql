-- 03_seed_demo.sql
-- Демо-данные, повторяющие текущее предзаполнение InMemoryDataStore.
-- Выполнять после скрипта 02_schema.sql внутри БД repit.

BEGIN;

-- Пользователи (5 записей).
INSERT INTO users (id, first_name, last_name, email, role, created_at, is_active) VALUES
 (1, 'Иван',    'Петров',   'ivan.petrov@example.com',    0, '2024-01-15T00:00:00Z', TRUE),
 (2, 'Мария',   'Сидорова', 'maria.sidorova@example.com',  1, '2024-02-20T00:00:00Z', TRUE),
 (3, 'Алексей', 'Козлов',   'alexey.kozlov@example.com',  2, '2024-03-10T00:00:00Z', FALSE),
 (4, 'Елена',   'Новикова', 'elena.novikova@example.com',  1, '2024-04-05T00:00:00Z', TRUE),
 (5, 'Дмитрий', 'Волков',   'dmitry.volkov@example.com',  3, '2024-05-12T00:00:00Z', TRUE)
ON CONFLICT (id) DO NOTHING;

-- Продукты (5 записей).
INSERT INTO products (id, name, description, price, category, in_stock, created_at) VALUES
 (1, 'Ноутбук',     'Мощный ноутбук для работы и игр', 89990.00, 0, TRUE,  '2024-01-10T00:00:00Z'),
 (2, 'Футболка',    'Удобная хлопковая футболка',      1990.00,  1, TRUE,  '2024-02-15T00:00:00Z'),
 (3, 'Книга Angular','Полное руководство по Angular',  3500.00,  3, FALSE, '2024-03-20T00:00:00Z'),
 (4, 'Кофемашина',  'Автоматическая кофемашина',       45990.00, 0, TRUE,  '2024-04-05T00:00:00Z'),
 (5, 'Шоколад',     'Молочный шоколад 70% какао',      450.00,   2, TRUE,  '2024-05-01T00:00:00Z')
ON CONFLICT (id) DO NOTHING;

-- Упражнения (4 записи), привязанные к пользователю id = 1 (Иван Петров).
INSERT INTO exercises (id, user_id, name, description, sets, reps, weight, duration, is_completed, completed_at) VALUES
 (1, 1, 'Отжимания',    'Классические отжимания от пола', 3, 15, NULL, NULL, TRUE,  '2026-10-08T10:30:00Z'),
 (2, 1, 'Приседания',   'Приседания со штангой',          4, 12, 60,   NULL, TRUE,  '2026-10-08T10:45:00Z'),
 (3, 1, 'Планка',       'Статическое упражнение на кор',  3, 1,  NULL, 60,   TRUE,  '2026-10-08T11:00:00Z'),
 (4, 1, 'Подтягивания', 'Подтягивания на турнике',        3, 10, NULL, NULL, FALSE, NULL)
ON CONFLICT (id) DO NOTHING;

-- Синхронизация последовательностей SERIAL после ручной вставки id.
SELECT setval(pg_get_serial_sequence('users',     'id'), (SELECT MAX(id) FROM users));
SELECT setval(pg_get_serial_sequence('products',  'id'), (SELECT MAX(id) FROM products));
SELECT setval(pg_get_serial_sequence('exercises', 'id'), (SELECT MAX(id) FROM exercises));

COMMIT;
