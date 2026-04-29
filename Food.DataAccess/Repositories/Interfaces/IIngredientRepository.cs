using Food.DataAccess.Entities;

namespace Food.DataAccess.Repositories.Interfaces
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