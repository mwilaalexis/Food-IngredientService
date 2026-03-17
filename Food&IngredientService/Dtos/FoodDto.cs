namespace Food_IngredientService.Dtos
{
    public class FoodDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Calories { get; set; }
        public string ImagePath { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
        public List<IngredientDto> Ingredients { get; set; }
        public List<string> Tags { get; set; }
    }
}
