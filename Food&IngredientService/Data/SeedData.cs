using Food_IngredientService.Models;

namespace Food_IngredientService.Data
{
    public static class SeedData
    {
        public static void Initialize(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<FoodDbContext>();
            var ingredients = new List<Ingredient>
            {
                new Ingredient { Name="Salt",        ImagePath="/images/ingredients/salt.jpg",        Unit="g" },
                new Ingredient { Name="Pepper",      ImagePath="/images/ingredients/pepper.jpg",      Unit="g" },
                new Ingredient { Name="Olive Oil",   ImagePath="/images/ingredients/olive_oil.jpg",   Unit="ml" },
                new Ingredient { Name="Garlic",      ImagePath="/images/ingredients/garlic.jpg",      Unit="clove" },
                new Ingredient { Name="Onion",       ImagePath="/images/ingredients/onion.jpg",       Unit="piece" },
                new Ingredient { Name="Paprika",     ImagePath="/images/ingredients/paprika.jpg",     Unit="g" },
                new Ingredient { Name="Cumin",       ImagePath="/images/ingredients/cumin.jpg",       Unit="g" },
                new Ingredient { Name="Basil",       ImagePath="/images/ingredients/basil.jpg",       Unit="g" },
                new Ingredient { Name="Oregano",     ImagePath="/images/ingredients/oregano.jpg",     Unit="g" },
                new Ingredient { Name="Thyme",       ImagePath="/images/ingredients/thyme.jpg",       Unit="g" },
                new Ingredient { Name="Butter",      ImagePath="/images/ingredients/butter.jpg",      Unit="g" },
                new Ingredient { Name="Milk",        ImagePath="/images/ingredients/milk.jpg",        Unit="ml" },
                new Ingredient { Name="Flour",       ImagePath="/images/ingredients/flour.jpg",       Unit="g" },
                new Ingredient { Name="Sugar",       ImagePath="/images/ingredients/sugar.jpg",       Unit="g" },
                new Ingredient { Name="Honey",       ImagePath="/images/ingredients/honey.jpg",       Unit="ml" },
                new Ingredient { Name="Tomato",      ImagePath="/images/ingredients/tomato.jpg",      Unit="piece" },
                new Ingredient { Name="Lemon",       ImagePath="/images/ingredients/lemon.jpg",       Unit="piece" },
                new Ingredient { Name="Ginger",      ImagePath="/images/ingredients/ginger.jpg",      Unit="g" },
                new Ingredient { Name="Soy Sauce",   ImagePath="/images/ingredients/soy_sauce.jpg",   Unit="ml" },
                new Ingredient { Name="Vinegar",     ImagePath="/images/ingredients/vinegar.jpg",     Unit="ml" }
            };


            var foods = new List<Food>
            {
                new Food { Name="Grilled Chicken", Description="Lean protein", Calories=165, Protein=31, Carbs=0, Fat=3, DietType="balanced", Tags="high_protein,meat,low_carb", ImagePath="/images/foods/grilled_chicken.jpg" },
                new Food { Name="Oatmeal", Description="Whole grain oats", Calories=68, Protein=2, Carbs=12, Fat=1, DietType="balanced", Tags="whole_grain,breakfast,vegetarian", ImagePath="/images/foods/oatmeal.jpg" },
                new Food { Name="Tofu", Description="Plant protein", Calories=76, Protein=8, Carbs=2, Fat=5, DietType="vegan", Tags="vegan,soy,high_protein", ImagePath="/images/foods/tofu.jpg" },
                new Food { Name="Apple", Description="Fresh fruit", Calories=52, Protein=0, Carbs=14, Fat=0, DietType="balanced", Tags="fruit,low_fat", ImagePath="/images/foods/apple.jpg" },
                new Food { Name="Salmon", Description="Omega-3 rich fish", Calories=208, Protein=20, Carbs=0, Fat=13, DietType="balanced", Tags="fish,omega3,high_protein", ImagePath="/images/foods/salmon.jpg" },
                new Food { Name="Brown Rice", Description="Whole grain rice", Calories=111, Protein=2, Carbs=23, Fat=1, DietType="balanced", Tags="whole_grain,carbs", ImagePath="/images/foods/brown_rice.jpg" },
                new Food { Name="Broccoli", Description="Green vegetable", Calories=34, Protein=3, Carbs=7, Fat=0, DietType="balanced", Tags="vegetable,low_carb", ImagePath="/images/foods/broccoli.jpg" },
                new Food { Name="Avocado", Description="Healthy fats", Calories=160, Protein=2, Carbs=9, Fat=15, DietType="keto", Tags="healthy_fat,keto", ImagePath="/images/foods/avocado.jpg" },
                new Food { Name="Eggs", Description="Protein source", Calories=155, Protein=13, Carbs=1, Fat=11, DietType="balanced", Tags="protein,breakfast", ImagePath="/images/foods/eggs.jpg" },
                new Food { Name="Greek Yogurt", Description="High protein dairy", Calories=59, Protein=10, Carbs=3, Fat=0, DietType="balanced", Tags="dairy,high_protein", ImagePath="/images/foods/greek_yogurt.jpg" },

                new Food { Name="Banana", Description="Fruit rich in potassium", Calories=89, Protein=1, Carbs=23, Fat=0, DietType="balanced", Tags="fruit", ImagePath="/images/foods/banana.jpg" },
                new Food { Name="Lentils", Description="Plant protein", Calories=116, Protein=9, Carbs=20, Fat=0, DietType="vegan", Tags="vegan,legume,high_protein", ImagePath="/images/foods/lentils.jpg" },
                new Food { Name="Chickpeas", Description="Legume rich in fiber", Calories=164, Protein=9, Carbs=27, Fat=2, DietType="vegan", Tags="vegan,legume", ImagePath="/images/foods/chickpeas.jpg" },
                new Food { Name="Spinach", Description="Leafy green", Calories=23, Protein=3, Carbs=3, Fat=0, DietType="balanced", Tags="vegetable,low_carb", ImagePath="/images/foods/spinach.jpg" },
                new Food { Name="Almonds", Description="Healthy nuts", Calories=579, Protein=21, Carbs=22, Fat=50, DietType="keto", Tags="nuts,healthy_fat", ImagePath="/images/foods/almonds.jpg" },
                new Food { Name="Quinoa", Description="Complete protein grain", Calories=120, Protein=4, Carbs=21, Fat=2, DietType="balanced", Tags="whole_grain,vegetarian", ImagePath="/images/foods/quinoa.jpg" },
                new Food { Name="Shrimp", Description="Low-fat seafood", Calories=99, Protein=24, Carbs=0, Fat=0, DietType="balanced", Tags="seafood,high_protein", ImagePath="/images/foods/shrimp.jpg" },
                new Food { Name="Sweet Potato", Description="Complex carbs", Calories=86, Protein=1, Carbs=20, Fat=0, DietType="balanced", Tags="carbs,vegetable", ImagePath="/images/foods/sweet_potato.jpg" },
                new Food { Name="Peanut Butter", Description="Nut spread", Calories=588, Protein=25, Carbs=20, Fat=50, DietType="balanced", Tags="nuts,high_fat", ImagePath="/images/foods/peanut_butter.jpg" },
                new Food { Name="Cottage Cheese", Description="High protein dairy", Calories=98, Protein=11, Carbs=3, Fat=4, DietType="balanced", Tags="dairy,high_protein", ImagePath="/images/foods/cottage_cheese.jpg" }
            };



            if (context.Ingredients.Any())
                return;
            if (context.Foods.Any())
                return;

            context.Ingredients.AddRange(
               ingredients
            );
            context.Foods.AddRange(
                foods
             );

            context.SaveChanges();
        }
    }

}
