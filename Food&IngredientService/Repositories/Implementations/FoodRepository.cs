using Food_IngredientService.Data;
using Food_IngredientService.Dtos;
using Food_IngredientService.Models;
using Food_IngredientService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Food_IngredientService.Repositories.Implementations
{
    public class FoodRepository : IFoodRepository
    {
        private readonly FoodDbContext _context;

        public FoodRepository(FoodDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Food>> GetAllAsync()
        {
            return await _context.Foods.Include(x=>x.FoodIngredients).AsNoTracking().ToListAsync();
        }

        public async Task<Food> GetByIdAsync(Guid id)
        {
            return await _context.Foods.Include(x=>x.FoodIngredients).ThenInclude(fi => fi.Ingredient).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task AddAsync(Food food)
        {
            await _context.Foods.AddAsync(food);
        }

        public async Task UpdateAsync(Food food)
        {
            _context.Foods.Update(food);
        }

        public async Task DeleteAsync(Food food)
        {
            _context.Foods.Remove(food);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Food>> GetCompatibleFood(string[] avoidList, string dietStyle)
        {
            var loweredAvoid = avoidList.Select(a => a.ToLower()).ToArray();

            return await _context.Foods
                .Include(f => f.FoodIngredients)
                    .ThenInclude(fi => fi.Ingredient)
                .Where(f => f.DietType.ToLower() == dietStyle.ToLower())
                .Where(f => !f.FoodIngredients
                    .Any(fi => loweredAvoid.Contains(fi.Ingredient.Name.ToLower())))
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<IEnumerable<Food>> GetAllFoodDetails(string dietStyle, string[] avoidTags, int page, int pageSize)
        {
            var loweredAvoid = avoidTags.Select(a => a.ToLower()).ToArray();

            return await _context.Foods
                .Include(f => f.FoodIngredients)
                    .ThenInclude(fi => fi.Ingredient)
                .Where(f => f.DietType.ToLower() == dietStyle.ToLower())
                .Where(f => !f.FoodIngredients
                    .Any(fi => loweredAvoid.Contains(fi.Ingredient.Name.ToLower())))
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

    }
}
