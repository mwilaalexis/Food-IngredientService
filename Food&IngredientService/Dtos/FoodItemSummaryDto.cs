namespace Food_IngredientService.Dtos
{
    public class FoodItemSummaryDto
    {
        public Guid Id {  get; set; }
        public string Name {  get; set; }
        public double Calories {  get; set; }
        public double Protein {  get; set; }
        public double Carbs { get; set; }
        public double Fat {  get; set; }
        public List<string> Tags {  get; set; }

    }
}
