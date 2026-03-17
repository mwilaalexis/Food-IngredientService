using AutoMapper;
using Food_IngredientService.Dtos;
using Food_IngredientService.Models;
using Food_IngredientService.Repositories.Interfaces;
using Food_IngredientService.Services.Interfaces;


namespace Food_IngredientService.Services.Implementation
{

    public class IngredientService : IIngredientService
    {
        private readonly IIngredientRepository _ingredientRepository;
        private readonly IMapper _mapper;

        public IngredientService(IIngredientRepository ingredientRepository, IMapper mapper)
        {
            _ingredientRepository = ingredientRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<IngredientDto>> GetAllIngredients()
        {
            var ingredients = await _ingredientRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<IngredientDto>>(ingredients);
        }

        public async Task<IngredientDto> GetIngredientById(Guid id)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id);

            if (ingredient == null)
                throw new Exception("Ingredient not found");

            return _mapper.Map<IngredientDto>(ingredient);
        }

        public async Task<IngredientDto> CreateIngredient(IngredientDto dto)
        {
            var ingredient = _mapper.Map<Ingredient>(dto);

            ingredient.Id = Guid.NewGuid();

            await _ingredientRepository.AddAsync(ingredient);
            await _ingredientRepository.SaveChangesAsync();

            return _mapper.Map<IngredientDto>(ingredient);
        }

        public async Task<IngredientDto> UpdateIngredient(Guid id, IngredientDto dto)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id);

            if (ingredient == null)
                throw new Exception("Ingredient not found");

            _mapper.Map(dto, ingredient);

            await _ingredientRepository.UpdateAsync(ingredient);
            await _ingredientRepository.SaveChangesAsync();

            return _mapper.Map<IngredientDto>(ingredient);
        }

        public async Task DeleteIngredient(Guid id)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id);

            if (ingredient == null)
                throw new Exception("Ingredient not found");

            await _ingredientRepository.DeleteAsync(ingredient);
            await _ingredientRepository.SaveChangesAsync();
        }
    }
}
