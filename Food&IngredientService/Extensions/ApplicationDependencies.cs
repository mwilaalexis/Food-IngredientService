using Food_IngredientService.Data;
using Food_IngredientService.Mapping;
using Food_IngredientService.Repositories.Implementations;
using Food_IngredientService.Repositories.Interfaces;
using Food_IngredientService.Services.Implementation;
using Food_IngredientService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Food_IngredientService.Extensions
{
    public static class ApplicationDependencies
    {
        public static WebApplicationBuilder AddDatabase(this WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<FoodDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            return builder;
        }

        public static IServiceCollection AddMapping(this IServiceCollection services)
        {
            services.AddAutoMapper(cfr=>cfr.AddProfile<FoodMappingProfile>());

            return services;
        }

        public static void ApplicationsServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();
            builder.Services.AddScoped<IFoodRepository, FoodRepository>();
            builder.Services.AddScoped<IFoodService, FoodService>();
            builder.Services.AddScoped<IIngredientService, IngredientService>();
            builder.Services.AddMapping();
            builder.AddDatabase();
        }
    }

}

