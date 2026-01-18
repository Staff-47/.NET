# CatalogService (Проєкт №2: SQL Server + EF Core)

Це готовий шаблон під лабораторну **Проєкт №2 — SQL Server + EF Core (Code First + Fluent API)**.

## Що тут є (вимоги з методички)
- 4–6 сутностей (у нас 5): `Product`, `Category`, `ProductCategory` (M:N), `ProductDetail` (1:1), `ProductImage` (1:N).
- Показані всі типи звʼязків: 1:1, 1:N, M:N.
- PK/FK, UNIQUE, INDEX, CHECK constraints через Fluent API.
- Seed-дані (початкове наповнення) — `CatalogSeed.SeedAsync()`.
- CRUD API (контролери): `/api/products`, `/api/categories`.

## Швидкий старт (Windows + LocalDB)
1. Встановіть **.NET 8 SDK**.
2. Відкрийте папку `CatalogService` у Visual Studio або VS Code.
3. Перевірте рядок підключення у `appsettings.json`:
   - За замовчуванням: `(localdb)\\MSSQLLocalDB`.
   - Якщо у вас інший SQL Server — замініть `Server=...`.
4. Встановіть EF CLI (один раз):
   ```bash
   dotnet tool install --global dotnet-ef
   ```
5. Створіть міграцію та БД:
   ```bash
   dotnet restore
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
6. Запустіть проєкт:
   ```bash
   dotnet run
   ```
7. Відкрийте Swagger:
   - `https://localhost:xxxx/swagger`

> **Примітка:** у `Program.cs` є виклик `CatalogSeed.SeedAsync(db);`.
> Він додасть тестові категорії/продукти, якщо БД порожня.

## Приклади запитів
- Список продуктів (пошук + пагінація):
  - `GET /api/products?q=chicken&page=1&pageSize=20`
- Отримати продукт:
  - `GET /api/products/1`
- Створити продукт:
  - `POST /api/products` (JSON див. Swagger)

## Як оформити як “артефакти” для здачі
1. **Опис контексту**: “Каталог товарів”.
2. **ERD**: сутності + звʼязки (можна зробити діаграму в SSMS або будь-якому ERD-інструменті).
3. **DDL**: після `dotnet ef migrations add ...` відкрийте файл міграції й/або згенеруйте SQL:
   ```bash
   dotnet ef migrations script
   ```
4. **Індекси/обмеження**: подивіться `OnModelCreating` у `CatalogDbContext.cs`.

## Важливо
Я згенерував і структурував **весь вихідний код**, але в цьому середовищі (де я збираю архів) немає встановленого `dotnet`, тому я **не можу тут зібрати/прогнати міграції**. На вашому ПК команди вище відпрацюють.
