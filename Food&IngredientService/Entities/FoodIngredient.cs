namespace Food_IngredientService.Models
{
    public class FoodIngredient
    {
        public Guid FoodId { get; set; }
        public Food Food { get; set; }
        public Guid IngredientId { get; set; }
        public Ingredient Ingredient { get; set; }
        public double Quantity { get; set; }
    }
}
