using Food_IngredientService.Models;

namespace Food_IngredientService.Repositories.Interfaces
{
    public interface IIngredientRepository
    {
        Task AddAsync(Ingredient ingredient);
        Task DeleteAsync(Ingredient ingredient);
        Task<IEnumerable<Ingredient>> GetAllAsync();
        Task<Ingredient> GetByIdAsync(Guid id);
        Task SaveChangesAsync();
        Task UpdateAsync(Ingredient ingredient);
    }
}