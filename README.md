# Курсова робота — «Розсадник гортензій»

## Технології

- C#, .NET 8, ASP.NET Core MVC
- Entity Framework Core, SQLite
- xUnit, Moq
- Selenium WebDriver

## Структура проєкту

- **Hydrangeas** — вебзастосунок для продажу саджанців гортензій, розроблений за архітектурою ASP.NET Core MVC.
- **Hydrangeas.Tests** — проєкт із тестами для перевірки роботи застосунку:
  - `UnitTests` — модульне тестування бізнес-логіки та інтеграційне тестування репозиторію `PlantRepository` у файлі `PlantRepository.сs`.
  - `SeleniumTests` — автоматизоване тестування користувацького інтерфейсу за допомогою Selenium WebDriver.

## Запуск проєкту

```bash
dotnet run --project Hydrangeas/Hydrangeas.csproj
```

Застосунок буде доступний за адресою: http://localhost:5033.

## Запуск тестів

```bash
# Запуск усіх тестів
dotnet test Hydrangeas.Tests/Hydrangeas.Tests.csproj

# Запуск тестів окремого класу
dotnet test Hydrangeas.Tests/Hydrangeas.Tests.csproj --filter "FullyQualifiedName~PlantRepositoryTests"
```

Для виконання Selenium-тестів необхідно попередньо запустити вебзастосунок за вказаною адресою та мати встановлений браузер Google Chrome. Також рекомендується запускати UI-тести окремими класами, щоб уникнути можливого впливу одного тесту на результати виконання інших