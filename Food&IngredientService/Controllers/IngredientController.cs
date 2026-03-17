using Food_IngredientService.Dtos;
using Food_IngredientService.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Food_IngredientService.Controllers
{

    [ApiController]
    [Route("api/ingredients")]
    public class IngredientController : ControllerBase
    {
        private readonly IIngredientService _ingredientService;

        public IngredientController(IIngredientService ingredientService)
        {
            _ingredientService = ingredientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetIngredients()
        {
            var ingredients = await _ingredientService.GetAllIngredients();
            return Ok(ingredients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetIngredient(Guid id)
        {
            var ingredient = await _ingredientService.GetIngredientById(id);
            return Ok(ingredient);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIngredient([FromBody] IngredientDto dto)
        {
            var ingredient = await _ingredientService.CreateIngredient(dto);
            return Ok(ingredient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateIngredient(Guid id, [FromBody] IngredientDto dto)
        {
            var ingredient = await _ingredientService.UpdateIngredient(id, dto);
            return Ok(ingredient);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIngredient(Guid id)
        {
            await _ingredientService.DeleteIngredient(id);
            return NoContent();
        }
    }
}
