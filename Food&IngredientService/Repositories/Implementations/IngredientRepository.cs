using Food_IngredientService.Data;
using Food_IngredientService.Models;
using Food_IngredientService.Repositories.Interfaces;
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

        public async Task AddAsync(Ingredient ingredient)
        {
            await _context.Ingredients.AddAsync(ingredient);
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
    }
}
