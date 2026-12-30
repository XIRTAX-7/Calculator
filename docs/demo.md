# Попробовать Calculator

Запустите `dotnet run --project src/Calculator.Web`. Введите `2400 × (1 − 15%)` и нажмите Enter. Получится **2040**. Нажмите на расчёт в истории, замените 15 на 20 и снова нажмите Enter. Новая сумма — **1920**.

[Тёмная тема](images/desktop.png) · [Светлая тема](images/mobile.png) · [Пример вывода CLI](images/cli.png)

## Вычисления из файла

```powershell
Get-Content examples/expressions.txt | dotnet run --no-launch-profile --project src/Calculator.Cli -- --json
```

Вторая строка файла специально содержит деление на ноль. CLI вернёт код 1, но посчитает и третью строку.

## Порядок операций

```text
> calc-cli --postfix "2400 * 15%"
RPN  2400 15 % *
360
```

[Разбор алгоритма](algorithm.md)
