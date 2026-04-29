using AutoMapper;
using Food.core.Dtos;
using Food.core.Services.Interfaces;
using Food.DataAccess.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Food.core.Services.Implementation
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


        public async Task<FoodDto> GetFoodById(Guid id)
        {
            var food = await _foodRepository.GetByIdAsync(id);

            if (food == null)
                throw new KeyNotFoundException("Food not found");

            return _mapper.Map<FoodDto>(food);
        }


        public async Task<IEnumerable<FoodDto>> GetAllFoodWithDetailsAsync(string dietStyle, string[] avoidTags, int page, int pageSize)
        {
            var foods = await _foodRepository
                .GetAllFoodDetails(dietStyle, avoidTags, page, pageSize);
            var DetailsFood = foods.Select(CalculateNutrition);
            

            return _mapper.Map<IEnumerable<FoodDto>>(foods);
        }


        public async Task<IEnumerable<FoodItemSummaryDto>> GetCompatibleFood(string[] avoidList, string dietStyle)
        {
            var result = await _foodRepository.GetCompatibleFood(avoidList, dietStyle);

            if (result == null || !result.Any())
                return Enumerable.Empty<FoodItemSummaryDto>();

            return _mapper.Map<IEnumerable<FoodItemSummaryDto>>(result);
        }

        public async Task<FoodDto> CreateFood(CreateFoodDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));


            if (dto.Document != null)
            {
                dto.ImagePath = await SaveFileAsync(dto.Document, "foods");

            }


            if (dto.Ingredients != null)
            {
                foreach (var ing in dto.Ingredients)
                {
                    if (ing.Document != null)
                    {
                        ing.ImagePath = await SaveFileAsync(ing.Document, "ingredients");
                    }
                }
            }

            var food = _mapper.Map<DataAccess.Entities.Food>(dto);


            var existsFood = await _foodRepository.ExistsByNameAsync(food.Name);
            if (existsFood != null)
                throw new InvalidOperationException("Food already exists");


            await _foodRepository.AddAsync(food);
            await _foodRepository.SaveChangesAsync();


            var savedFood = await _foodRepository.GetByIdAsync(food.Id);
            CalculateNutrition(savedFood);

            await _foodRepository.SaveChangesAsync();

            return _mapper.Map<FoodDto>(savedFood);
        }


        public async Task<FoodDto> UpdateFood(Guid id, CreateFoodDto dto)
        {
            var food = await _foodRepository.GetByIdAsync(id);

            if (food == null)
                throw new KeyNotFoundException("Food not found");


            if (dto.Document != null)
            {
                dto.ImagePath = await SaveFileAsync(dto.Document, "foods");
            }
            else
            {
                dto.ImagePath = food.ImagePath;
            }


            _mapper.Map(dto, food);

            await _foodRepository.UpdateAsync(food);
            await _foodRepository.SaveChangesAsync();


            var savedFood = await _foodRepository.GetByIdAsync(food.Id);
            CalculateNutrition(savedFood);

            await _foodRepository.SaveChangesAsync();

            return _mapper.Map<FoodDto>(savedFood);
        }

        public async Task DeleteFood(Guid id)
        {
            var food = await _foodRepository.GetByIdAsync(id);

            if (food == null)
                throw new KeyNotFoundException("Food not found");

            await _foodRepository.DeleteAsync(food);
            await _foodRepository.SaveChangesAsync();
        }


        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            var rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", folder);

            if (!Directory.Exists(rootPath))
                Directory.CreateDirectory(rootPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(rootPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"https://localhost:7152/images/{folder}/{fileName}";
        }

        private DataAccess.Entities.Food CalculateNutrition(DataAccess.Entities.Food food)
        {
            if (food.FoodIngredients == null || !food.FoodIngredients.Any())
                return new();

            food.Calories = food.FoodIngredients.Sum(i =>
                i.Ingredient.Calories * (i.Quantity / 100));

            food.Protein = food.FoodIngredients.Sum(i =>
                i.Ingredient.Protein * (i.Quantity / 100));

            food.Carbs = food.FoodIngredients.Sum(i =>
                i.Ingredient.Carbs * (i.Quantity / 100));

            food.Fat = food.FoodIngredients.Sum(i =>
                i.Ingredient.Fat * (i.Quantity / 100));
            return food;
        }
    }
}