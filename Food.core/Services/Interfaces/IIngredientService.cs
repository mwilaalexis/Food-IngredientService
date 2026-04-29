using Food.core.Dtos;

namespace Food.core.Services.Interfaces
{
    public interface IIngredientService
    {
        Task<IngredientDto> CreateIngredient(CreateIngredientDto dto);
        Task DeleteIngredient(Guid id);
        Task<IEnumerable<IngredientDto>> GetAllIngredients();
        Task<IngredientDto> GetIngredientById(Guid id);
        Task<IngredientDto> UpdateIngredient(Guid id, CreateIngredientDto dto);
    }
}