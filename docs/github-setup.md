# Настройка GitHub (ручные шаги)

После push выполните в настройках репозитория на GitHub:

## Description

```
Console arithmetic expression calculator in C# (.NET 8) using the Shunting-yard algorithm. Includes unit tests and CI.
```

## Topics

```
csharp, dotnet, calculator, shunting-yard, algorithm, console-app, cli, expression-parser, portfolio-project, xunit
```

## Release v1.0.0

```bash
git tag v1.0.0
git push origin v1.0.0
```

На странице Releases → **Draft a new release** → tag `v1.0.0`, заголовок «v1.0.0 — Portfolio release», описание из [CHANGELOG.md](../CHANGELOG.md).

Опционально — приложить publish-артефакт:

```bash
dotnet publish src/Calculator.Cli -c Release -r win-x64 --self-contained false
```
