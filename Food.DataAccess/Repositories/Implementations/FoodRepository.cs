using Food.DataAccess.Data;
using Food.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Food_IngredientService.Repositories.Implementations
{
    public class FoodRepository : IFoodRepository
    {
        private readonly FoodDbContext _context;

        public FoodRepository(FoodDbContext context)
        {
            _context = context;
        }

        public IDbContextTransaction StartTransaction()
        {
            return _context.Database.BeginTransaction();
        }

        public async Task<IEnumerable<Food.DataAccess.Entities.Food>> GetAllAsync()
        {
            return await _context.Foods.Include(x => x.FoodIngredients).ThenInclude(fi => fi.Ingredient).AsNoTracking().ToListAsync();
        }

        public async Task<Food.DataAccess.Entities.Food> GetByIdAsync(Guid id)
        {
            return await _context.Foods.Include(x => x.FoodIngredients).ThenInclude(fi => fi.Ingredient).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Food.DataAccess.Entities.Food food)
        {
            await _context.Foods.AddAsync(food);
        }

        public async Task UpdateAsync(Food.DataAccess.Entities.Food food)
        {
            _context.Foods.Update(food);
        }

        public async Task DeleteAsync(Food.DataAccess.Entities.Food food)
        {
            _context.Foods.Remove(food);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Food.DataAccess.Entities.Food>> GetCompatibleFood(string[] avoidList, string dietStyle)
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


        public async Task<IEnumerable<Food.DataAccess.Entities.Food>> GetAllFoodDetails( string? dietStyle = null,string[]? avoidTags = null,int page = 1,int pageSize = 10)
        {
            var query = _context.Foods
                .Include(f => f.FoodIngredients)
                    .ThenInclude(fi => fi.Ingredient)
                .AsQueryable();


            if (!string.IsNullOrWhiteSpace(dietStyle))
            {
                query = query.Where(f => f.DietType.ToLower() == dietStyle.ToLower());
            }


            if (avoidTags != null && avoidTags.Length > 0)
            {
                var loweredAvoid = avoidTags
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => t.ToLower().Trim())
                    .ToList();

                if (loweredAvoid.Any())
                {
                    query = query.Where(f => !f.FoodIngredients
                        .Any(fi => loweredAvoid.Contains(fi.Ingredient.Name.ToLower())));
                }
            }


            return await query
                .AsNoTracking()
                .OrderBy(f => f.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize).Include(Food => Food.FoodIngredients)
                .ThenInclude(fi => fi.Ingredient)
                .ToListAsync();
        }

        public async Task<Food.DataAccess.Entities.Food> ExistsByNameAsync(string name)
        {
            return await _context.Foods.Include(x => x.FoodIngredients).ThenInclude(fi => fi.Ingredient).AsNoTracking().FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower());

        }

      
    }
}
