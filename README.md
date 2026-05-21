# NutriGuide Food Service

Food and ingredient catalog microservice for the [NutriGuide](https://github.com/mwilaalexis/nutri-guide-web) platform.

## Responsibilities

- Manage foods and ingredients
- Expose REST APIs consumed by the meal plan service and the frontend (via gateway)
- Persist catalog data in SQL Server

## Tech stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- AutoMapper

## Architecture

Layered design with controllers, application services, repositories, and EF Core data access. DI registration is grouped in `ApplicationsServices()` extension methods.

## Run locally

```bash
dotnet run --project Food&IngredientService
```

Configure the connection string in `appsettings.json` (`FoodAndIngredientDb` on localhost by default). Default HTTP port: `5093`.

## Related repositories

| Service | Repository |
|---------|------------|
| Gateway | [nutri-guide-gateway](https://github.com/mwilaalexis/nutri-guide-gateway) |
| User service | [nutri-guide-user-service](https://github.com/mwilaalexis/nutri-guide-user-service) |
| Meal plans | [nutri-guide-plan-service](https://github.com/mwilaalexis/nutri-guide-plan-service) |
| Frontend | [nutri-guide-web](https://github.com/mwilaalexis/nutri-guide-web) |
