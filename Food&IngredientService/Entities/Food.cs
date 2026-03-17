namespace Food_IngredientService.Models
{
    public class Food
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string DietType { get; set; }     
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Tags { get; set; }         
        public int Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }

        public ICollection<FoodIngredient> FoodIngredients { get; set; }
    }

}
