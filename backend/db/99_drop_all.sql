-- 99_drop_all.sql
-- Полная очистка: таблицы, БД.
-- ВНИМАНИЕ: выполняет необратимое удаление данных.

-- Сначала удалить таблицы (в обратном порядке зависимостей).
DROP TABLE IF EXISTS exercises CASCADE;
DROP TABLE IF EXISTS products  CASCADE;
DROP TABLE IF EXISTS users     CASCADE;

-- Удалить саму базу данных (выполнять подключением к серверу, не к БД repit).
-- DROP DATABASE IF EXISTS repit;
