namespace Food_IngredientService.Dtos
{
    public class CreateIngredientDto
    {
        public string Name { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string ImagePath { get; set; }
    }
}
