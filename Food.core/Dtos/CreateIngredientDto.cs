using Microsoft.AspNetCore.Http;

namespace Food.core.Dtos
{
    public class CreateIngredientDto
    {
        public Guid IngredientId { get; set; }
        public IFormFile? Document { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double Quantity { get; set; }
        public string DietType { get; set; } = "Balanced";
        public double Calories { get; set; }      
        public double Protein { get; set; }    
        public double Carbs { get; set; }        
        public double Fat { get; set; }
    }
}
