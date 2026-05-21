using Food.DataAccess.Data;
using Food.DataAccess.Entities;
using Food.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Food_IngredientService.Repositories.Implementations
{
    public class IngredientRepository : IIngredientRepository
    {
        private readonly FoodDbContext _context;

        public IngredientRepository(FoodDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ingredient>> GetAllAsync()
        {
            return await _context.Ingredients.ToListAsync();
        }

        public async Task<Ingredient> GetByIdAsync(Guid id)
        {
            return await _context.Ingredients.FindAsync(id);
        }

      

        public async Task UpdateAsync(Ingredient ingredient)
        {
            _context.Ingredients.Update(ingredient);
        }

        public async Task DeleteAsync(Ingredient ingredient)
        {
            _context.Ingredients.Remove(ingredient);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task AddAsync(Ingredient ingredient)
        {
            var existingIngredient = await _context.Ingredients.FirstOrDefaultAsync(X=>X.Name == (ingredient.Name));

            if(existingIngredient == null)
            {
                await _context.Ingredients.AddAsync(ingredient);
                await _context.SaveChangesAsync();

            }

        }

        public async Task AddFoodIngredientAsync(FoodIngredient foodIngredients)
        {
            _context.FoodIngredients.Add(foodIngredients);
            await _context.SaveChangesAsync();
        }

       

        public async Task<Ingredient> GetByName(string name)
        {
           return await _context.Ingredients.FirstOrDefaultAsync(x => x.Name == name);
        }
    }
}
