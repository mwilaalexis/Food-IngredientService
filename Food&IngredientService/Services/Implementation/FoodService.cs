using Food_IngredientService.Dtos;
using Food_IngredientService.Models;
using AutoMapper;
using Food_IngredientService.Services.Interfaces;
using Food_IngredientService.Repositories.Interfaces;

namespace Food_IngredientService.Services.Implementation
{
     public class FoodService : IFoodService
    {
        private readonly IFoodRepository _foodRepository;
        private readonly IMapper _mapper;

        public FoodService(IFoodRepository foodRepository, IMapper mapper)
        {
            _foodRepository = foodRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FoodItemSummaryDto>> GetCompatibleFood(string[] avoidList,string dietStyle)
        {
            var compatible = await _foodRepository.GetCompatibleFood(avoidList, dietStyle);

            if (compatible == null)
                throw new Exception("Food not found");

            return _mapper.Map<IEnumerable<FoodItemSummaryDto>>(compatible);
        }

        public async Task<FoodDto> GetFoodById(Guid id)
        {
            var food = await _foodRepository.GetByIdAsync(id);

            if (food == null)
                throw new Exception("Food not found");

            return _mapper.Map<FoodDto>(food);
        }

        public async Task<FoodDto> CreateFood(CreateFoodDto dto)
        {
            var food = _mapper.Map<Food>(dto);

            food.Id = Guid.NewGuid();

            await _foodRepository.AddAsync(food);
            await _foodRepository.SaveChangesAsync();

            return _mapper.Map<FoodDto>(food);
        }

        public async Task<FoodDto> UpdateFood(Guid id, CreateFoodDto dto)
        {
            var food = await _foodRepository.GetByIdAsync(id);

            if (food == null)
                throw new Exception("Food not found");

            _mapper.Map(dto, food);

            await _foodRepository.UpdateAsync(food);
            await _foodRepository.SaveChangesAsync();

            return _mapper.Map<FoodDto>(food);
        }

        public async Task DeleteFood(Guid id)
        {
            var food = await _foodRepository.GetByIdAsync(id);

            if (food == null)
                throw new Exception("Food not found");

            await _foodRepository.DeleteAsync(food);
            await _foodRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<FoodDto>> GetAllFoodWithDetailsAsync(string dietStyle, string[] avoidTags, int page, int pageSize)
        {
            var food = await _foodRepository.GetAllFoodDetails(dietStyle,avoidTags,page,pageSize);

            return _mapper.Map<IEnumerable<FoodDto>>(food);
        }
    }
}

