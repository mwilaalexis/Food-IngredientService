using Food.DataAccess.Entities;
using Microsoft.EntityFrameworkCore.Storage;
namespace Food.DataAccess.Repositories.Interfaces;

public interface IFoodRepository
{
    Task AddAsync(Entities.Food food);
    Task DeleteAsync(Entities.Food food);
    Task<Entities.Food> ExistsByNameAsync(string name);
    Task<IEnumerable<Entities.Food>> GetAllAsync();
    Task<IEnumerable<Entities.Food>> GetAllFoodDetails(string dietStyle, string[] avoidTags, int page, int pageSize);
    Task<Entities.Food> GetByIdAsync(Guid id);
    Task<IEnumerable<Entities.Food>> GetCompatibleFood(string[] avoidList, string dietStyle);
    Task SaveChangesAsync();
    IDbContextTransaction StartTransaction();
    Task UpdateAsync(Entities.Food food);
}
