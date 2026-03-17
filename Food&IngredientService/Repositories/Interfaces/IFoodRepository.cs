using Food_IngredientService.Dtos;
using Food_IngredientService.Models;

namespace Food_IngredientService.Repositories.Interfaces
{
    public interface IFoodRepository
    {
        Task AddAsync(Food food);
        Task DeleteAsync(Food food);
        Task<IEnumerable<Food>> GetAllAsync();
        Task<IEnumerable<Food>> GetAllFoodDetails(string dietStyle, string[] avoidTags, int page, int pageSize);
        Task<Food> GetByIdAsync(Guid id);
        Task<IEnumerable<Food>> GetCompatibleFood(string[] avoidList, string dietStyle);
        Task SaveChangesAsync();
        Task UpdateAsync(Food food);
    }
}