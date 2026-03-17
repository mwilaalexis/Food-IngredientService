using Food_IngredientService.Dtos;

namespace Food_IngredientService.Services.Interfaces
{
    public interface IFoodService
    {
        Task<FoodDto> CreateFood(CreateFoodDto dto);
        Task DeleteFood(Guid id);
        Task<IEnumerable<FoodItemSummaryDto>> GetCompatibleFood(string[] avoidList, string dietStyle);
        Task<FoodDto> GetFoodById(Guid id);
        Task<FoodDto> UpdateFood(Guid id, CreateFoodDto dto);
        Task<IEnumerable<FoodDto>> GetAllFoodWithDetailsAsync(string dietStyle, string[] avoidTags, int page, int pageSize);
    }
}