# CarTracker API

REST API za sledenje vozilom in njihovim stroškom (gorivo, servis, deli ipd.), narejen za vajo in portfolio.

## Tehnologije
- C# / ASP.NET Core Web API (.NET 9)
- Entity Framework Core 9
- SQLite
- Swagger / OpenAPI (Swashbuckle)

## Funkcionalnosti
- CRUD za vozila (`Vehicle`)
- CRUD za stroške (`Expense`)
- Iskanje stroškov po znamki vozila (`GET /Expense/by-brand/{carBrand}`)
- Validacija vhodnih podatkov (`DataAnnotations`)
- Preverjanje tujih ključev (FK check z `Any()`)
- Preprečevanje ciklov v JSON serializaciji (`ReferenceHandler.IgnoreCycles`)

## Struktura projekta
- `Controllers/` – API endpointi (`VehichleController`, `ExpenseController`)
- `Models/` – entitete (`Vehicle`, `Expense`)
- `Data/` – `AppDbContext`
- `Migrations/` – EF Core migracije

## Kako zagnati projekt lokalno

1. Kloniraj repozitorij:
   ```bash
   git clone https://github.com/TVOJ-USERNAME/cartracker.git
   cd cartracker/CarTracker