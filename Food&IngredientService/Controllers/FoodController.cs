using Food.core.Dtos;
using Food.core.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Food_IngredientService.Controllers
{
    [ApiController]
    [Route("api/foods")]
    public class FoodController : ControllerBase
    {
        private readonly IFoodService _foodService;

        public FoodController(IFoodService foodService)
        {
            _foodService = foodService;
        }


        [HttpGet]
        public async Task<IActionResult> GetFoods([FromQuery] string? dietStyle, [FromQuery] string? avoidTags, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var avoidList = string.IsNullOrWhiteSpace(avoidTags)
                ? Array.Empty<string>()
                : avoidTags.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var foods = await _foodService.GetAllFoodWithDetailsAsync(dietStyle ?? string.Empty, avoidList, page, pageSize);

            return Ok(foods);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetFood(Guid id)
        {
            var food = await _foodService.GetFoodById(id);

            return Ok(food);
        }


        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateFood([FromForm] CreateFoodDto dto)
        {
            var createdFood = await _foodService.CreateFood(dto);

            return CreatedAtAction(
                nameof(GetFood),
                new { id = createdFood.Id },
                createdFood);
        }


        [HttpPut("{id:guid}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateFood(Guid id, [FromForm] CreateFoodDto dto)
        {
            var updatedFood = await _foodService.UpdateFood(id, dto);

            return Ok(updatedFood);
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteFood(Guid id)
        {
            await _foodService.DeleteFood(id);

            return NoContent();
        }


        [HttpGet("compatible")]
        public async Task<IActionResult> GetCompatibleFoods(
            [FromQuery] string? dietStyle,
            [FromQuery] string? avoidTags)
        {
            var avoidList = string.IsNullOrWhiteSpace(avoidTags)
                ? Array.Empty<string>()
                : avoidTags.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var foods = await _foodService.GetCompatibleFood(
                avoidList,
                dietStyle ?? string.Empty);

            return Ok(foods);
        }
    }
}