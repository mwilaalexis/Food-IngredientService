namespace Food.DataAccess.Entities
{
    public class FoodIngredient
    {
        public Guid Id { get; set; }
        public Guid FoodId { get; set; }
        public Food Food { get; set; }
        public Guid IngredientId { get; set; }
        public Ingredient Ingredient { get; set; }
        public double Quantity { get; set; }
    }
}
