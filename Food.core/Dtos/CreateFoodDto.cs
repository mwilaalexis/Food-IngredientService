using Microsoft.AspNetCore.Http;

namespace Food.core.Dtos
{
    public class CreateFoodDto
    {
        public string Name { get; set; } = string.Empty;
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
        public string DietType { get; set; } = string.Empty;
        public string Recipe { get; set; } = string.Empty;
        public IFormFile? Document { get; set; }
        public string Tags { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public List<CreateIngredientDto> Ingredients { get; set; } = new List<CreateIngredientDto>();
    }
}
