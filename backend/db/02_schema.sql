-- 02_schema.sql
-- Схема базы данных repit в третьей нормальной форме (3НФ).
-- Выполнять после создания БД (скрипт 01_create_database.sql) внутри БД repit.

BEGIN;

-- Таблица пользователей.
CREATE TABLE IF NOT EXISTS users (
    id          SERIAL PRIMARY KEY,
    first_name  VARCHAR(50)  NOT NULL,
    last_name   VARCHAR(50)  NOT NULL,
    email       VARCHAR(254) NOT NULL,
    role        INTEGER      NOT NULL DEFAULT 1,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_active   BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_users_email UNIQUE (email),
    CONSTRAINT ck_users_role   CHECK (role BETWEEN 0 AND 3),
    CONSTRAINT ck_users_names  CHECK (char_length(trim(first_name)) >= 2
                                    AND char_length(trim(last_name))  >= 2)
);

-- Таблица продуктов каталога.
CREATE TABLE IF NOT EXISTS products (
    id          SERIAL PRIMARY KEY,
    name        VARCHAR(120) NOT NULL,
    description TEXT         NOT NULL DEFAULT '',
    price       NUMERIC(18,2) NOT NULL DEFAULT 0,
    category    INTEGER      NOT NULL DEFAULT 4,
    in_stock    BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    CONSTRAINT ck_products_price    CHECK (price >= 0),
    CONSTRAINT ck_products_category CHECK (category BETWEEN 0 AND 4)
);

-- Таблица упражнений (привязана к пользователю-владельцу тренировки).
CREATE TABLE IF NOT EXISTS exercises (
    id            SERIAL PRIMARY KEY,
    user_id       INTEGER      NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    name          VARCHAR(120) NOT NULL,
    description   TEXT         NOT NULL DEFAULT '',
    sets          INTEGER      NOT NULL DEFAULT 1,
    reps          INTEGER      NOT NULL DEFAULT 1,
    weight        INTEGER      NULL,
    duration      INTEGER      NULL,
    is_completed  BOOLEAN      NOT NULL DEFAULT FALSE,
    completed_at  TIMESTAMPTZ  NULL,
    CONSTRAINT ck_ex_sets  CHECK (sets >= 0),
    CONSTRAINT ck_ex_reps  CHECK (reps >= 0)
);

-- Индексы для поиска и внешнего ключа.
CREATE INDEX IF NOT EXISTS idx_exercises_user_id ON exercises(user_id);
CREATE INDEX IF NOT EXISTS idx_products_category ON products(category);
CREATE INDEX IF NOT EXISTS idx_users_is_active   ON users(is_active);

COMMIT;
