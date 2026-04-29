using AutoMapper;
using Food.core.Dtos;
using Food.DataAccess.Entities;

namespace Food_IngredientService.Mapping
{
    public class FoodMappingProfile : Profile
    {
        public FoodMappingProfile()
        {
            // Ingredient → IngredientDto
            CreateMap<Ingredient, IngredientDto>();

            // Food → FoodDto
            CreateMap<Food.DataAccess.Entities.Food, FoodDto>()
                .ForMember(dest => dest.Tags,
                    opt => opt.MapFrom(src =>
                        src.Tags != null
                            ? src.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                            : new List<string>()))
                .ForMember(dest => dest.Ingredients,
                    opt => opt.MapFrom(src =>
                        src.FoodIngredients.Select(fi => new IngredientDto
                        {
                            Id = fi.Ingredient.Id,
                            Name = fi.Ingredient.Name,
                            ImagePath = fi.Ingredient.ImagePath,
                            Unit = fi.Ingredient.Unit,
                            Quantity = fi.Quantity
                        })
                    ));

            // FoodDto → Food (on ignore FoodIngredients)
            CreateMap<FoodDto, Food.DataAccess.Entities.Food>()
                .ForMember(dest => dest.FoodIngredients, opt => opt.Ignore());

            // CreateFoodDto → Food
            CreateMap<CreateFoodDto, Food.DataAccess.Entities.Food>()
                .ForMember(dest => dest.FoodIngredients, opt => opt.Ignore());

            // CreateIngredientDto → FoodIngredient
            CreateMap<CreateIngredientDto, FoodIngredient>()
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Ingredient, opt => opt.MapFrom(src => new Ingredient
                {
                    Name = src.Name,
                    Unit = src.Unit,
                    ImagePath = src.ImagePath
                }));

            // Food → FoodItemSummaryDto
            CreateMap<Food.DataAccess.Entities.Food, FoodItemSummaryDto>()
                .ForMember(dest => dest.Tags,
                    opt => opt.MapFrom(src =>
                        src.Tags != null
                            ? src.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                            : new List<string>()))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));
        }
    }
}
