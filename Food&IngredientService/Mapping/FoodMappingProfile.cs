
using AutoMapper;
using Food_IngredientService.Dtos;
using Food_IngredientService.Models;

namespace Food_IngredientService.Mapping
{ 
    public class FoodMappingProfile : Profile
    {
        public FoodMappingProfile()
        {
            CreateMap<Food, FoodDto>()
              .ForMember(dest => dest.Tags,
                   opt => opt.MapFrom(src =>
                       src.Tags != null
                           ? src.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                           : new List<string>()
                   ));


            CreateMap<CreateFoodDto, Food>();

            CreateMap<Ingredient, IngredientDto>();

            CreateMap<IngredientDto, Ingredient>();

            CreateMap<Food, FoodItemSummaryDto>()
               .ForMember(dest => dest.Tags,
                   opt => opt.MapFrom(src =>
                       src.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                   ));

        }
    }
}
