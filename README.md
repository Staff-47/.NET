# NET №01 — 3 проєкти (3 БД для мікросервісів)

## Склад архіву
- **Проєкт №1 (SQL Server + ADO.NET & Dapper)**: папки `Project.Api`, `Project.Bll`, `Project.Dal`, `Project.Domain`.
- **Проєкт №2 (SQL Server + EF Core)**: папка `CatalogService`.
- **Проєкт №3 (MongoDB)**: папка `ReviewsService/Reviews.Api`.
- Скрипти та приклади: папка `Databases`.

Відкрийте рішення **Lab01_All.sln** у Visual Studio 2022+.

## Проєкт №1 (Dapper)
1. Створіть БД SQL Server з `Databases/project1_orders.sql`.
2. У `Project.Api/appsettings.json` задайте `DefaultConnection`.
3. Запустіть `Project.Api`.

## Проєкт №2 (EF Core)
1. У `CatalogService/appsettings.json` задайте `DefaultConnection`.
2. Створіть БД:
   - `dotnet ef migrations add InitialCreate`
   - `dotnet ef database update`
3. Запустіть `CatalogService`.

## Проєкт №3 (MongoDB)
1. Запустіть MongoDB (`mongodb://localhost:27017`) або змініть `Reviews.Api/appsettings.json`.
2. (Опційно) Імпорт прикладів: `Databases/project3_reviews.mongodb`.
3. Запустіть `Reviews.Api`.
