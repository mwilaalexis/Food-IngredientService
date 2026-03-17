using Food_IngredientService.Dtos;

namespace Food_IngredientService.Services.Interfaces
{
    public interface IIngredientService
    {
        Task<IngredientDto> CreateIngredient(IngredientDto dto);
        Task DeleteIngredient(Guid id);
        Task<IEnumerable<IngredientDto>> GetAllIngredients();
        Task<IngredientDto> GetIngredientById(Guid id);
        Task<IngredientDto> UpdateIngredient(Guid id, IngredientDto dto);
    }
}