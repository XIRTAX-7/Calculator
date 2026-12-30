<h1 align="center">Calculator</h1>
<p align="center"><strong>Калькулятор выражений для браузера и терминала</strong><br>
Считает локально, поддерживает проценты и показывает порядок операций.</p>

<p align="center">
  <a href="https://github.com/XIRTAX-7/Calculator/actions/workflows/ci.yml"><img alt="CI" src="https://github.com/XIRTAX-7/Calculator/actions/workflows/ci.yml/badge.svg?branch=master"></a>
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square">
  <img alt="C sharp" src="https://img.shields.io/badge/C%23-14-282933?style=flat-square">
  <img alt="Windows x64" src="https://img.shields.io/badge/Windows-x64-2864b3?style=flat-square">
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/license-MIT-476835?style=flat-square"></a>
</p>

<p align="center"><a href="README.en.md">English</a> · <a href="#запуск">Запуск</a> · <a href="docs/demo.md">Примеры</a> · <a href="docs/algorithm.md">Алгоритм</a> · <a href="https://github.com/XIRTAX-7/Calculator/releases">Релизы</a></p>

![Calculator в тёмной теме с клавиатурой и пятью вычислениями в истории](docs/images/desktop.png)

## Запуск

| Вариант | С чего начать |
| --- | --- |
| **Web** | В распакованном архиве Web откройте `Calculator.exe`. В браузере появится калькулятор. Чтобы остановить локальный сервер, нажмите Ctrl+C в консоли. |
| **CLI** | Откройте `calc-cli.exe` для диалога или передайте выражение в кавычках из PowerShell. |

Для автономных сборок Windows x64 достаточно распаковать соответствующий ZIP из [релизов](https://github.com/XIRTAX-7/Calculator/releases). Отдельная установка .NET не требуется. Для запуска из исходников нужен SDK .NET 10.

```powershell
git clone https://github.com/XIRTAX-7/Calculator.git
cd Calculator
dotnet run --project src/Calculator.Web
```

Для консоли выполните `dotnet run --project src/Calculator.Cli`. Обе версии используют одну библиотеку `Calculator.Core`.

## Работа с выражениями

<table>
<tr><td width="34%"><img src="docs/images/mobile.png" alt="Светлая тема при ширине окна 390 пикселей"></td>
<td valign="top">

### Клавиатура и мышь

- Введите выражение. Результат обновится автоматически.
- **Enter** или **=** добавляет расчёт в историю. **Esc** очищает поле.
- Нажмите строку в истории, чтобы изменить выражение. Последние 50 расчётов доступны до перезагрузки страницы.
- Кнопка копирования переносит число без разделителей тысяч, с десятичной точкой.

### Примеры

| Выражение | Результат |
| --- | ---: |
| `0,1 + 0.2` | 0,3 |
| `2400 × 15%` | 360 |
| `2400 × (1 − 15%)` | 2040 |
| `−(2 + 3) × −4` | 20 |
| `1 ÷ (5 − 5)` | Ошибка |

**Процент делит на 100.** Выражение `200 + 10%` даёт 200,1. Для прибавления 10% используйте `200 × 1,10`.

</td></tr>
</table>

## Консоль и автоматизация

![Примеры вывода calc-cli](docs/images/cli.png)

```powershell
.\calc-cli.exe "(1280 + 320) * 1.2"
.\calc-cli.exe --postfix "2400 * 15%"
@("1/2", "1/0", "12+3") | .\calc-cli.exe --json
```

В интерактивном режиме доступны `help`, `history`, `clear`, `exit`. В пакетном режиме одна непустая строка соответствует одному ответу. С флагом `--json` программа выдаёт JSON Lines. Число в поле `result` передаётся строкой для сохранения точности. Код завершения равен `1`, если хотя бы одно вычисление не удалось. Остальные строки обрабатываются.

## Как это работает

`Ввод → нормализация → сортировочная станция → постфиксная запись → стек decimal`

- [Алгоритм на примере](docs/algorithm.md) и [структура проекта](docs/architecture.md).
- До 1024 символов на выражение. Используется точность .NET `decimal`. Для умножения нужен явный знак. Научная запись и переменные не поддерживаются.
- Веб-сервер слушает только `127.0.0.1`. История остаётся в памяти вкладки. Внешние скрипты и облачные сервисы для вычислений не используются.

## Проверка и выпуск

```powershell
dotnet test Calculator.sln -c Release
dotnet format Calculator.sln --verify-no-changes
./scripts/release.ps1
./scripts/verify-release.ps1
```

[Сборка релиза](docs/release.md) · [Изменения](CHANGELOG.md) · [Как помочь](CONTRIBUTING.md) · [MIT](LICENSE)
