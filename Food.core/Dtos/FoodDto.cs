

namespace Food.core.Dtos
{
    public class FoodDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Calories { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string recipe { get; set; } = string.Empty;
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
        public List<IngredientDto> Ingredients { get; set; } = new List<IngredientDto>();
        public List<string?> Tags { get; set; } = new List<string?>();
    }
}
