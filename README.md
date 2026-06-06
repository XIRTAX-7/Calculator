# Calculator

*Консольный калькулятор выражений на алгоритме сортировочной станции — C# / .NET 8*

[English](README.en.md)

![CI](https://github.com/XIRTAX-7/Calculator/actions/workflows/ci.yml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

Интерактивный консольный калькулятор арифметических выражений. Ядро реализует алгоритм **сортировочной станции (Shunting-yard)** без сторонних parser-библиотек.

## Демо

```
Введите выражение: (2+3)*4
20
Введите выражение: 2+3*4
14
Введите выражение: -5+3
-2
Введите выражение: 10/0
Ошибка: деление на ноль
Введите выражение: exit
```

Полный пример сессии: [examples/sample-session.txt](examples/sample-session.txt)

## Почему это интересно

- **Алгоритм:** классический Shunting-yard (Dijkstra, 1961) — инфикс → постфикс → вычисление через стек
- **Архитектура:** разделение `Calculator.Core` (логика) и `Calculator.Cli` (I/O) для тестируемости
- **Качество:** 35 unit-тестов на парсер, вычислитель, валидатор и edge cases
- **CI:** автоматическая сборка и тесты на каждый push/PR

## Возможности

| Поддерживается | Не поддерживается |
|----------------|-------------------|
| `+`, `-`, `*`, `/` | Степени (`^`) |
| Скобки `()` | Функции (`sin`, `cos`) |
| Унарный минус (`-5`, `(-2)`) | Переменные |
| Целые и дробные числа | |

## Быстрый старт

**Требования:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/XIRTAX-7/Calculator.git
cd Calculator
dotnet build
dotnet run --project src/Calculator.Cli
```

## Тесты

```bash
dotnet test
```

## Архитектура

```
src/Calculator.Cli          → REPL, ввод/вывод
src/Calculator.Core         → парсинг, валидация, вычисление
tests/Calculator.Core.Tests → unit-тесты
```

Подробнее: [docs/architecture.md](docs/architecture.md), [docs/algorithm.md](docs/algorithm.md)

## Сборка исполняемого файла

```bash
dotnet publish src/Calculator.Cli -c Release -r win-x64 --self-contained false
```

Артефакт: `src/Calculator.Cli/bin/Release/net8.0/win-x64/publish/`

> Артефакты сборки (`bin/`, `obj/`) не коммитятся в репозиторий.

## Автор

**[XIRTAX-7](https://github.com/XIRTAX-7)** — pet project / algorithm practice, 2016 → 2026 (миграция на .NET 8)

## Лицензия

[MIT](LICENSE)
