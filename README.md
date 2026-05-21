# Food and Ingredient Service

Food and ingredient catalog microservice for the [NutriGuide](https://github.com/mwilaalexis/NutriGuideUI) platform.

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
| Gateway | [NutriGuidGateway](https://github.com/mwilaalexis/NutriGuidGateway) |
| Auth and profiles | [AuthAndUserProfileService](https://github.com/mwilaalexis/AuthAndUserProfileService) |
| Meal plans | [FoodPlanService](https://github.com/mwilaalexis/FoodPlanService) |
| Frontend | [NutriGuideUI](https://github.com/mwilaalexis/NutriGuideUI) |
