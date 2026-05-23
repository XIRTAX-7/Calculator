# Архитектура

## Обзор

Проект разделён на три слоя: библиотека ядра, консольный хост и тесты.

```
┌─────────────────────┐
│   Calculator.Cli    │  REPL, Console I/O
└──────────┬──────────┘
           │ uses
┌──────────▼──────────┐
│  Calculator.Core    │  Чистая бизнес-логика
│  ─────────────────  │
│  ExpressionValidator│
│  ExpressionParser   │
│  ExpressionEvaluator│
│  ExpressionCalculator (facade)
└──────────┬──────────┘
           │ tested by
┌──────────▼──────────┐
│ Calculator.Core.Tests│
└─────────────────────┘
```

## Поток данных

```
Ввод пользователя
       │
       ▼
ExpressionCalculator.Calculate()
       │
       ├── ExpressionValidator.TryValidate()  → ошибка? → сообщение
       │
       ├── ExpressionNormalizer.Normalize() → унарный минус, пробелы
       │
       ├── ExpressionParser.ToPostfix()     → "2 3 4 * +"
       │
       └── ExpressionEvaluator.Evaluate()    → 14.0
```

## Компоненты

### `ExpressionValidator`

Проверяет синтаксис до вычисления: допустимые символы, скобки, операторы, деление на ноль. Возвращает `ValidationResult` — без привязки к консоли.

### `ExpressionParser`

Реализует Shunting-yard: инфикс → постфикс.

### `ExpressionEvaluator`

Вычисляет постфиксное выражение через стек `double`.

### `ExpressionCalculator`

Фасад: validate → normalize → parse → evaluate. Единая точка входа для CLI и тестов.

### `Calculator.Cli`

Только цикл ввода-вывода. Команды `exit` / `quit` для выхода.

## Почему Core отделён от Cli

1. **Тестируемость** — логику можно покрыть unit-тестами без эмуляции консоли
2. **Повторное использование** — Core можно подключить к другому UI (GUI, API) без изменений
3. **SRP** — валидатор не пишет в `Console`, CLI не содержит алгоритм парсинга

## Структура репозитория

```
Calculator/
├── src/
│   ├── Calculator.Core/
│   └── Calculator.Cli/
├── tests/
│   └── Calculator.Core.Tests/
├── docs/
├── examples/
└── Calculator.sln
```
