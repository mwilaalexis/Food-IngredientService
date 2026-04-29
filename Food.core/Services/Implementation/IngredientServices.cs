using AutoMapper;
using Food.core.Dtos;
using Food.core.Services.Interfaces;
using Food.DataAccess.Entities;
using Food.DataAccess.Repositories.Interfaces;

namespace Food.core.Services.Implementation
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
            try
            {
                return _mapper.Map<IEnumerable<IngredientDto>>(ingredients);
            }
            catch (Exception ex)
            {
                // Ceci va nous permettre de voir l'erreur exacte dans les logs
                Console.WriteLine("AutoMapper Error: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;   // on relance pour voir le 500
            }
        }

        public async Task<IngredientDto> GetIngredientById(Guid id)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id);

            if (ingredient == null)
                throw new Exception("Ingredient not found");

            return _mapper.Map<IngredientDto>(ingredient);
        }

        public async Task<IngredientDto> CreateIngredient(CreateIngredientDto dto) // Utilise CreateIngredientDto
        {
            if (dto.Document != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/ingredients");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Document.FileName)}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Document.CopyToAsync(stream);
                }
                dto.ImagePath = fileName;
            }

            var ingredient = _mapper.Map<Ingredient>(dto);
            ingredient.Id = Guid.NewGuid();

            await _ingredientRepository.AddAsync(ingredient);
            await _ingredientRepository.SaveChangesAsync();

            return _mapper.Map<IngredientDto>(ingredient);
        }

        public async Task<IngredientDto> UpdateIngredient(Guid id, CreateIngredientDto dto)
        {
            var ingredient = await _ingredientRepository.GetByIdAsync(id);
            if (ingredient == null) throw new Exception("Ingredient not found");

            if (dto.Document != null)
            {

                if (!string.IsNullOrEmpty(ingredient.ImagePath))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/ingredients", ingredient.ImagePath);
                    if (File.Exists(oldPath)) File.Delete(oldPath);
                }


                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Document.FileName)}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/ingredients", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await dto.Document.CopyToAsync(stream);
                }
                dto.ImagePath = fileName;
            }
            else
            {
                dto.ImagePath = ingredient.ImagePath;
            }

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
