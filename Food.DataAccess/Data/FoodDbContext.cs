using Food.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Food.DataAccess.Data
{
    public class FoodDbContext : DbContext
    {
        public DbSet<Entities.Food> Foods { get; set; }

        public DbSet<Ingredient> Ingredients { get; set; }

        public DbSet<FoodIngredient> FoodIngredients { get; set; }

        public FoodDbContext(DbContextOptions<FoodDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<FoodIngredient>()
                .HasKey(fi => new { fi.FoodId, fi.IngredientId });

            builder.Entity<FoodIngredient>()
                .HasOne(fi => fi.Food)
                .WithMany(f => f.FoodIngredients)
                .HasForeignKey(fi => fi.FoodId);

            builder.Entity<FoodIngredient>()
                .HasOne(fi => fi.Ingredient)
                .WithMany(i => i.FoodIngredients)
                .HasForeignKey(fi => fi.IngredientId);
        }
    }
}
