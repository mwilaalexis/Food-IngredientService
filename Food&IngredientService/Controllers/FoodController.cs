using Food_IngredientService.Dtos;
using Food_IngredientService.Services.Interfaces;

namespace Food_IngredientService.Controllers
{
    using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> GetFoods([FromQuery] string dietStyle, [FromQuery] string avoidTags,int page,int pageSize)
        {
            var avoidList = avoidTags?.Split(',') ?? Array.Empty<string>();

            var foods = await _foodService.GetAllFoodWithDetailsAsync(dietStyle, avoidList, page,pageSize);

            return Ok(foods);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFood(Guid id)
        {
            var food = await _foodService.GetFoodById(id);
            return Ok(food);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFood([FromBody] CreateFoodDto dto)
        {
            var food = await _foodService.CreateFood(dto);
            return CreatedAtAction(nameof(GetFood), new { id = food.Id }, food);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFood(Guid id, [FromBody] CreateFoodDto dto)
        {
            var food = await _foodService.UpdateFood(id, dto);
            return Ok(food);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(Guid id)
        {
            await _foodService.DeleteFood(id);
            return NoContent();
        }

        [HttpGet("compatible")]
        public async Task<IActionResult> GetCompatibleFoods([FromQuery] string dietStyle,[FromQuery] string avoidTags)
        {
            var avoidList = avoidTags?.Split(',') ?? Array.Empty<string>();

            var foods = await _foodService.GetCompatibleFood(avoidList,dietStyle);

            return Ok(foods);
        }

    }
}

