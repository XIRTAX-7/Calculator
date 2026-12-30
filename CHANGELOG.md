# Changelog

Формат основан на [Keep a Changelog](https://keepachangelog.com/ru/1.1.0/).

## [1.1.0] — подготовлено к выпуску

- Локальный Web UI с историей, копированием и двумя темами.
- CLI с аргументами, JSON Lines, пакетным вводом и выводом постфиксной записи.
- Арифметика decimal, проценты, унарный минус, точка и запятая.
- Исправлена обработка деления на ноль, ошибочного синтаксиса и конца входного потока.
- .NET 10 и автономные архивы Windows x64.

## [1.0.0] - 2026-06-06

### Added

- Миграция на .NET 8 (SDK-style solution)
- Разделение на `Calculator.Core` и `Calculator.Cli`
- Классы `ExpressionParser`, `ExpressionEvaluator`, `ExpressionValidator`, `ExpressionCalculator`
- 35 unit-тестов (xUnit)
- GitHub Actions CI
- Документация: `docs/algorithm.md`, `docs/architecture.md`, `docs/demo.md`
- Пример сессии: `examples/sample-session.txt`
- Команды выхода: `exit`, `quit`
- Обработка деления на ноль
- Поддержка дробных чисел

### Changed

- Рефакторинг legacy-кода (.NET Framework 4.5 → .NET 8)
- Лицензия GPL-3 → MIT
- README с описанием ценности проекта и quick start

### Removed

- Legacy-проект `Calculator/Calculator/` (.NET Framework 4.5)
- Артефакты сборки из репозитория (`bin/`, `obj/`, `.exe`)

[1.0.0]: https://github.com/XIRTAX-7/Calculator/releases/tag/v1.0.0
