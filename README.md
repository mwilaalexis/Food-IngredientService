# NutriGuide - Food Service

Backend API for the food and ingredient catalog used in meal plans.

## What this project does

This service stores and exposes **foods** and **ingredients** (names, nutrition info, images). The meal plan service and the frontend read this data when building plans.

## Main features

- CRUD operations for foods
- CRUD operations for ingredients
- REST API consumed via the gateway
- SQL Server persistence with Entity Framework

## Technologies

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- AutoMapper

## Where this fits in NutriGuide

```
Client -> API Gateway -> Food Service (this repo) -> SQL Server
                              ^
                              |
                        Plan Service reads food data
```

## Prerequisites

- .NET 8 SDK
- SQL Server (local instance)

## Run locally

1. Clone the repository:
   ```bash
   git clone https://github.com/mwilaalexis/nutri-guide-food-service.git
   cd nutri-guide-food-service
   ```
2. Set the database connection string in `Food&IngredientService/appsettings.json`.
3. Create/update the database (migrations or ensure-created, depending on your setup).
4. Run the API:
   ```bash
   dotnet run --project "Food&IngredientService/Food&IngredientService"
   ```
5. Open Swagger: `https://localhost:7152/swagger` or `http://localhost:5093/swagger`.

## API overview

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/foods` | List foods |
| GET | `/api/foods/{id}` | Get one food |
| POST | `/api/foods` | Create food |
| PUT | `/api/foods/{id}` | Update food |
| DELETE | `/api/foods/{id}` | Delete food |
| GET/POST/... | `/api/ingredients/...` | Same pattern for ingredients |

Exact routes may vary slightly; use Swagger for the full list.

## Suggested folder structure

```
nutri-guide-food-service/
├── Food&IngredientService/   # Web API project
├── Food.core/                # Domain models, interfaces
├── Food.DataAccess/          # EF Core, repositories
└── README.md
```

## Skills demonstrated

- Building CRUD REST APIs
- Entity Framework Core
- Layered project structure (API / business / data)
- Integration in a multi-service application

## Ideas to improve for recruiters

- [ ] Seed sample foods in README or a `Data/Seed` script
- [ ] Add validation examples on DTOs
- [ ] Add a minimal integration test
- [ ] Document image upload paths if used

## Related repositories

- [nutri-guide-gateway](https://github.com/mwilaalexis/nutri-guide-gateway)
- [nutri-guide-user-service](https://github.com/mwilaalexis/nutri-guide-user-service)
- [nutri-guide-plan-service](https://github.com/mwilaalexis/nutri-guide-plan-service)
- [nutri-guide-web](https://github.com/mwilaalexis/nutri-guide-web)

## Author

**Alex Mwila** - [@mwilaalexis](https://github.com/mwilaalexis)
