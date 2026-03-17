namespace Food_IngredientService.Dtos
{
    public class CreateFoodDto
    {
        public string Name { get; set; }
        public int Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
        public string DietType { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Tags { get; set; }
        public List<CreateIngredientDto> Ingredients { get; set; }
    }
}
