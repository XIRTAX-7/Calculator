# Contributing

Спасибо за интерес к проекту!

## Как внести изменения

1. Сделайте fork репозитория
2. Создайте ветку: `git checkout -b feature/my-change`
3. Внесите изменения
4. Убедитесь, что проходят проверки:
   ```bash
   dotnet build Calculator.sln -c Release
   dotnet test Calculator.sln -c Release
   ```
5. Откройте Pull Request с кратким описанием изменений

## Стиль кода

- Следуйте [.editorconfig](.editorconfig)
- Бизнес-логика — только в `Calculator.Core`
- Новое поведение покрывайте unit-тестами в `Calculator.Core.Tests`

## Сообщения коммитов

Используйте понятные префиксы: `feat:`, `fix:`, `docs:`, `test:`, `chore:`.
