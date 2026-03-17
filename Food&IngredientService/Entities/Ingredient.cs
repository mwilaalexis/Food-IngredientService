namespace Food_IngredientService.Models
{
    public class Ingredient
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public string Unit { get; set; }
        public ICollection<FoodIngredient> FoodIngredients { get; set; }
    }
}
