using Microsoft.AspNetCore.Http;

namespace Food.core.Dtos
{
    public class CreateIngredientDto
    {
        public IFormFile? Document { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double Quantity { get; set; }
        public string DietType { get; set; } = "Balanced";
        public double Calories { get; set; }      // per unit
        public double Protein { get; set; }       // per unit
        public double Carbs { get; set; }         // per unit
        public double Fat { get; set; }
    }
}
