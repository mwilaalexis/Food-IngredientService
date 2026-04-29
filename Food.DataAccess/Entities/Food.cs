using System.Reflection.Metadata;

namespace Food.DataAccess.Entities
{
    public class Food
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DietType { get; set; } = string.Empty;    
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;         
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
        public string Recipe { get; set; } = string.Empty;

        public ICollection<FoodIngredient> FoodIngredients { get; set; }= new HashSet<FoodIngredient>();
    }

}
