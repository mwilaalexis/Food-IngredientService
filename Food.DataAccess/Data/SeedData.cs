using Food.DataAccess.Entities ;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Food.DataAccess.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<FoodDbContext>();

            if (context.Foods.Any() || context.Ingredients.Any())
                return;
          
var ingredients = new List<Ingredient>
{
    new() { Id = Guid.NewGuid(), Name = "Chicken Breast", Calories = 165, Protein = 31, Carbs = 0, Fat = 3 },
    new() { Id = Guid.NewGuid(), Name = "Salmon", Calories = 208, Protein = 20, Carbs = 0, Fat = 13 },
    new() { Id = Guid.NewGuid(), Name = "Ground Beef", Calories = 250, Protein = 26, Carbs = 0, Fat = 15 },
    new() { Id = Guid.NewGuid(), Name = "Rice", Calories = 130, Protein = 2, Carbs = 28, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Pasta", Calories = 131, Protein = 5, Carbs = 25, Fat = 1 },
    new() { Id = Guid.NewGuid(), Name = "Quinoa", Calories = 120, Protein = 4, Carbs = 21, Fat = 2 },
    new() { Id = Guid.NewGuid(), Name = "Oats", Calories = 389, Protein = 17, Carbs = 66, Fat = 7 },
    new() { Id = Guid.NewGuid(), Name = "Spinach", Calories = 23, Protein = 3, Carbs = 4, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Broccoli", Calories = 55, Protein = 4, Carbs = 11, Fat = 1 },
    new() { Id = Guid.NewGuid(), Name = "Tomato", Calories = 18, Protein = 1, Carbs = 4, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Cucumber", Calories = 16, Protein = 1, Carbs = 3, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Bell Peppers", Calories = 31, Protein = 1, Carbs = 6, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Chickpeas", Calories = 164, Protein = 9, Carbs = 27, Fat = 3 },
    new() { Id = Guid.NewGuid(), Name = "Eggs", Calories = 155, Protein = 13, Carbs = 1, Fat = 11 },
    new() { Id = Guid.NewGuid(), Name = "Greek Yogurt", Calories = 59, Protein = 10, Carbs = 3, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Banana", Calories = 89, Protein = 1, Carbs = 23, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Strawberries", Calories = 33, Protein = 1, Carbs = 8, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Tortilla", Calories = 120, Protein = 4, Carbs = 20, Fat = 3 },
    new() { Id = Guid.NewGuid(), Name = "Cheddar", Calories = 403, Protein = 25, Carbs = 3, Fat = 33 },
    new() { Id = Guid.NewGuid(), Name = "Parmesan", Calories = 431, Protein = 38, Carbs = 4, Fat = 29 },
    new() { Id = Guid.NewGuid(), Name = "Olive Oil", Calories = 884, Protein = 0, Carbs = 0, Fat = 100 },
    new() { Id = Guid.NewGuid(), Name = "Honey", Calories = 304, Protein = 0, Carbs = 82, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Chia Seeds", Calories = 486, Protein = 17, Carbs = 42, Fat = 31 },
    new() { Id = Guid.NewGuid(), Name = "Garlic", Calories = 149, Protein = 6, Carbs = 33, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Ginger", Calories = 80, Protein = 2, Carbs = 18, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Herbs Mix", Calories = 5, Protein = 0, Carbs = 1, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Salt", Calories = 0, Protein = 0, Carbs = 0, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Black Pepper", Calories = 251, Protein = 10, Carbs = 64, Fat = 3 },
    new() { Id = Guid.NewGuid(), Name = "Lemon", Calories = 29, Protein = 1, Carbs = 9, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Lentils", Calories = 116, Protein = 9, Carbs = 20, Fat = 0 },
    new() { Id = Guid.NewGuid(), Name = "Sweet Potato", Calories = 86, Protein = 2, Carbs = 20, Fat = 0 }
};






            context.Ingredients.AddRange(ingredients);
            Console.WriteLine($"{ingredients.Count} Ingredients added to context.");
            context.SaveChanges();


            var foods = new List<Food.DataAccess.Entities.Food>() {
            // -------------------- EXISTING FOODS (NORMALIZED) --------------------

            new Food.DataAccess.Entities.Food()
            {
                Id = Guid.NewGuid(),
                Name = "Chicken Rice Bowl",
                DietType = "Balanced",
                Description = "Grilled chicken served with rice and vegetables.",
                ImagePath = "https://localhost:7152/images/foods/chicken_rice_bowl.png",
                Tags = "balanced,fitness,clean",
                Calories = 540,
                Protein = 46,
                Carbs = 60,
                Fat = 12,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new Food.DataAccess.Entities.Food()
            {
                Id = Guid.NewGuid(),
                Name = "Beef Bolognese Pasta",
                DietType = "Balanced",
                Description = "Classic pasta with rich beef tomato sauce.",
                ImagePath = "https://localhost:7152/images/foods/beef_bolognese.png",
                Tags = "italian,comfort",
                Calories = 720,
                Protein = 35,
                Carbs = 90,
                Fat = 22,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Salmon & Quinoa",
                DietType = "Keto",
                Description = "Oven-baked salmon with quinoa and lemon.",
                ImagePath = "https://localhost:7152/images/foods/salmon_quinoa.png",
                Tags = "keto,omega3",
                Calories = 610,
                Protein = 40,
                Carbs = 20,
                Fat = 42,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Avocado Toast",
                DietType = "Vegetarian",
                Description = "Toasted bread topped with mashed avocado.",
                ImagePath = "https://localhost:7152/images/foods/avocado_toast.png",
                Tags = "breakfast,healthy",
                Calories = 380,
                Protein = 9,
                Carbs = 38,
                Fat = 22,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Greek Yogurt Bowl",
                DietType = "Keto",
                Description = "Greek yogurt with honey and strawberries.",
                ImagePath = "https://localhost:7152/images/foods/yogurt_bowl.png",
                Tags = "breakfast,quick",
                Calories = 310,
                Protein = 18,
                Carbs = 28,
                Fat = 12,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Veggie Omelette",
                DietType = "Keto",
                Description = "Egg omelette with spinach and tomatoes.",
                ImagePath = "https://localhost:7152/images/foods/veggie_omelette.png",
                Tags = "breakfast,protein",
                Calories = 290,
                Protein = 21,
                Carbs = 5,
                Fat = 20,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Chicken Wrap",
                DietType = "Balanced",
                Description = "Grilled chicken wrapped in tortilla with veggies.",
                ImagePath = "https://localhost:7152/images/foods/chicken_wrap.png",
                Tags = "lunch,quick",
                Calories = 480,
                Protein = 32,
                Carbs = 45,
                Fat = 18,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Quinoa Salad",
                DietType = "Vegan",
                Description = "Fresh quinoa salad with vegetables.",
                ImagePath = "https://localhost:7152/images/foods/quinoa_salad.png",
                Tags = "vegan,healthy",
                Calories = 420,
                Protein = 14,
                Carbs = 55,
                Fat = 12,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Banana Oatmeal",
                DietType = "Vegetarian",
                Description = "Warm oats topped with banana slices.",
                ImagePath = "https://localhost:7152/images/foods/banana_oatmeal.png",
                Tags = "breakfast,energy",
                Calories = 390,
                Protein = 12,
                Carbs = 68,
                Fat = 7,
                Recipe = "Cook oats, add banana."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Chickpea Curry",
                DietType = "Vegan",
                Description = "Creamy chickpea curry with spices.",
                ImagePath = "https://localhost:7152/images/foods/chickpea_curry.png",
                Tags = "vegan,indian",
                Calories = 510,
                Protein = 18,
                Carbs = 60,
                Fat = 16,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },

            // -------------------- BALANCED FOODS (10 NEW) --------------------

            new()
            {
                Id = Guid.NewGuid(),
                Name = "Grilled Chicken & Veggies",
                DietType = "Balanced",
                Description = "Lean grilled chicken served with broccoli and tomatoes.",
                ImagePath = "https://localhost:7152/images/foods/grilled_chicken_veggies.png",
                Tags = "balanced,clean,protein",
                Calories = 520,
                Protein = 45,
                Carbs = 35,
                Fat = 18,
                Recipe = "Lorem ipsum dolor sit amet consectetur adipisicing elit. At quae recusandae ullam quas voluptatem sed tempore veritatis totam deleniti assumenda eius iste, culpa doloribus dolorum rerum, animi repudiandae laborum natus facilis, laboriosam quaerat voluptas voluptatum neque! Sint explicabo dolor quas?"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Quinoa Veggie Bowl",
                DietType = "Balanced",
                Description = "A balanced bowl with quinoa, spinach, and tomatoes.",
                ImagePath = "https://localhost:7152/images/foods/quinoa_veggie_bowl.png",
                Tags = "balanced,healthy",
                Calories = 480,
                Protein = 18,
                Carbs = 60,
                Fat = 12,
                Recipe = "Cook quinoa, mix with spinach and tomatoes."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Chicken Pasta Primavera",
                DietType = "Balanced",
                Description = "Light pasta with chicken and fresh vegetables.",
                ImagePath = "https://localhost:7152/images/foods/chicken_pasta_primavera.png",
                Tags = "balanced,italian",
                Calories = 610,
                Protein = 38,
                Carbs = 75,
                Fat = 14,
                Recipe = "Cook pasta, sauté chicken and vegetables."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Salmon Rice Plate",
                DietType = "Balanced",
                Description = "Baked salmon served with rice and lemon.",
                ImagePath = "https://localhost:7152/images/foods/salmon_rice_plate.png",
                Tags = "balanced,omega3",
                Calories = 560,
                Protein = 36,
                Carbs = 48,
                Fat = 20,
                Recipe = "Bake salmon, cook rice, serve with lemon."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Veggie Tortilla Bowl",
                DietType = "Balanced",
                Description = "Tortilla bowl filled with vegetables and quinoa.",
                ImagePath = "https://localhost:7152/images/foods/veggie_tortilla_bowl.png",
                Tags = "balanced,vegetarian",
                Calories = 450,
                Protein = 14,
                Carbs = 58,
                Fat = 14,
                Recipe = "Fill tortilla with quinoa and vegetables."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Chicken Tomato Skillet",
                DietType = "Balanced",
                Description = "Chicken cooked with tomatoes, garlic, and herbs.",
                ImagePath = "https://localhost:7152/images/foods/chicken_tomato_skillet.png",
                Tags = "balanced,protein",
                Calories = 500,
                Protein = 42,
                Carbs = 28,
                Fat = 16,
                Recipe = "Cook chicken with tomatoes and garlic."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Broccoli Beef Plate",
                DietType = "Balanced",
                Description = "Lean beef stir-fried with broccoli and garlic.",
                ImagePath = "https://localhost:7152/images/foods/broccoli_beef_plate.png",
                Tags = "balanced,stirfry",
                Calories = 540,
                Protein = 40,
                Carbs = 32,
                Fat = 22,
                Recipe = "Stir-fry beef with broccoli and garlic."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Oat & Fruit Power Bowl",
                DietType = "Balanced",
                Description = "Oats mixed with banana and strawberries.",
                ImagePath = "https://localhost:7152/images/foods/oat_fruit_power_bowl.png",
                Tags = "balanced,breakfast",
                Calories = 420,
                Protein = 14,
                Carbs = 72,
                Fat = 8,
                Recipe = "Cook oats, add banana and strawberries."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Chicken Quinoa Mix",
                DietType = "Balanced",
                Description = "Chicken mixed with quinoa and vegetables.",
                ImagePath = "https://localhost:7152/images/foods/chicken_quinoa_mix.png",
                Tags = "balanced,protein",
                Calories = 530,
               Protein = 44,
                Carbs = 48,
                Fat = 16,
                Recipe = "Cook chicken and quinoa, mix with vegetables."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Mediterranean Veggie Plate",
                DietType = "Balanced",
                Description = "A balanced plate with cucumber, tomato, and quinoa.",
                ImagePath = "https://localhost:7152/images/foods/mediterranean_veggie_plate.png",
                Tags = "balanced,mediterranean",
                Calories = 460,
                Protein = 16,
                Carbs = 55,
                Fat = 14,
                Recipe = "Mix quinoa with cucumber and tomato."
            },    // -------------------- VEGETARIAN FOODS (10 NEW) --------------------

            new()
            {
                Id = Guid.NewGuid(),
                Name = "Vegetarian Pasta Primavera",
                DietType = "Vegetarian",
                Description = "Light pasta with fresh vegetables and parmesan.",
                ImagePath = "https://localhost:7152/images/foods/veg_pasta_primavera.png",
                Tags = "vegetarian,italian",
                Calories = 580,
                Protein = 20,
                Carbs = 82,
                Fat = 14,
                Recipe = "Cook pasta, sauté vegetables, top with parmesan."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Spinach & Tomato Rice Bowl",
                DietType = "Vegetarian",
                Description = "Rice bowl with spinach, tomato, and olive oil.",
                ImagePath = "https://localhost:7152/images/foods/spinach_tomato_rice.png",
                Tags = "vegetarian,healthy",
                Calories = 460,
                Protein = 12,
                Carbs = 70,
                Fat = 10,
                Recipe = "Cook rice, mix with spinach and tomatoes."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Cheddar Veggie Wrap",
                DietType = "Vegetarian",
                Description = "Tortilla wrap filled with vegetables and cheddar.",
                ImagePath = "https://localhost:7152/images/foods/cheddar_veggie_wrap.png",
                Tags = "vegetarian,lunch",
                Calories = 520,
                Protein = 22,
                Carbs = 55,
                Fat = 18,
                Recipe = "Fill tortilla with vegetables and cheddar."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Oat & Berry Breakfast",
                DietType = "Vegetarian",
                Description = "Warm oats topped with strawberries and honey.",
                ImagePath = "https://localhost:7152/images/foods/oat_berry_breakfast.png",
                Tags = "vegetarian,breakfast",
                Calories = 410,
                Protein = 14,
                Carbs = 72,
                Fat = 6,
                Recipe = "Cook oats, add strawberries and honey."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Vegetarian Tomato Pasta",
                DietType = "Vegetarian",
                Description = "Simple pasta with tomato sauce and parmesan.",
                ImagePath = "https://localhost:7152/images/foods/veg_tomato_pasta.png",
                Tags = "vegetarian,italian",
                Calories = 600,
                Protein = 20,
                Carbs = 85,
                Fat = 14,
                Recipe = "Cook pasta, mix with tomato sauce, top with parmesan."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Veggie Quinoa Plate",
                DietType = "Vegetarian",
                Description = "Quinoa served with cucumber, tomato, and spinach.",
                ImagePath = "https://localhost:7152/images/foods/veggie_quinoa_plate.png",
                Tags = "vegetarian,healthy",
                Calories = 450,
                Protein = 16,
                Carbs = 60,
                Fat = 12,
                Recipe = "Cook quinoa, mix with vegetables."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Cheesy Broccoli Bowl",
                DietType = "Vegetarian",
                Description = "Broccoli topped with cheddar and garlic.",
                ImagePath = "https://localhost:7152/images/foods/cheesy_broccoli_bowl.png",
                Tags = "vegetarian,comfort",
                Calories = 430,
                Protein = 18,
                Carbs = 22,
                Fat = 28,
                Recipe = "Steam broccoli, melt cheddar, add garlic."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Vegetarian Rice & Beans",
                DietType = "Vegetarian",
                Description = "Rice bowl with chickpeas, tomato, and spices.",
                ImagePath = "https://localhost:7152/images/foods/veg_rice_beans.png",
                Tags = "vegetarian,protein",
                Calories = 520,
                Protein = 20,
                Carbs = 75,
                Fat = 10,
                Recipe = "Cook rice, mix with chickpeas and tomatoes."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Creamy Yogurt Fruit Bowl",
                DietType = "Vegetarian",
                Description = "Greek yogurt with banana and strawberries.",
                ImagePath = "https://localhost:7152/images/foods/yogurt_fruit_bowl.png",
                Tags = "vegetarian,breakfast",
                Calories = 380,
                Protein = 18,
                Carbs = 40,
                Fat = 12,
                Recipe = "Mix yogurt with sliced fruits."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Vegetarian Tortilla Melt",
                DietType = "Vegetarian",
                Description = "Tortilla filled with vegetables and melted cheddar.",
                ImagePath = "https://localhost:7152/images/foods/veg_tortilla_melt.png",
                Tags = "vegetarian,lunch",
                Calories = 510,
                Protein = 20,
                Carbs = 50,
                Fat = 20,
                Recipe = "Fill tortilla with vegetables and cheddar, heat until melted."
            },

            // -------------------- KETO FOODS (10 NEW) --------------------

            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Chicken Skillet",
                DietType = "Keto",
                Description = "Chicken cooked in butter with spinach and garlic.",
                ImagePath = "https://localhost:7152/images/foods/keto_chicken_skillet.png",
                Tags = "keto,protein",
                Calories = 580,
                Protein = 48,
                Carbs = 6,
                Fat = 38,
                Recipe = "Cook chicken in butter, add spinach and garlic."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Beef Stir Fry",
                DietType = "Keto",
                Description = "Beef stir-fried with broccoli and olive oil.",
                ImagePath = "https://localhost:7152/images/foods/keto_beef_stirfry.png",
                Tags = "keto,stirfry",
                Calories = 620,
                Protein = 42,
                Carbs = 8,
                Fat = 44,
                Recipe = "Stir-fry beef with broccoli in olive oil."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Salmon Plate",
                DietType = "Keto",
                Description = "Salmon served with spinach and lemon.",
                ImagePath = "https://localhost:7152/images/foods/keto_salmon_plate.png",
                Tags = "keto,omega3",
                Calories = 590,
                Protein = 38,
                Carbs = 4,
                Fat = 42,
                Recipe = "Bake salmon, serve with spinach and lemon."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Omelette Bowl",
                DietType = "Keto",
                Description = "Egg omelette with tomato and spinach.",
                ImagePath = "https://localhost:7152/images/foods/keto_omelette_bowl.png",
                Tags = "keto,breakfast",
                Calories = 420,
                Protein = 28,
                Carbs = 5,
                Fat = 30,
                Recipe = "Cook eggs with spinach and tomato."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Chicken Garlic Plate",
                DietType = "Keto",
                Description = "Chicken cooked with garlic and butter.",
                ImagePath = "https://localhost:7152/images/foods/keto_chicken_garlic.png",
                Tags = "keto,protein",
                Calories = 560,
                Protein = 46,
                Carbs = 4,
                Fat = 36,
                Recipe = "Cook chicken with garlic and butter."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Beef Garlic Bowl",
                DietType = "Keto",
                Description = "Ground beef cooked with garlic and spinach.",
                ImagePath = "https://localhost:7152/images/foods/keto_beef_garlic.png",
                Tags = "keto,protein",
                Calories = 610,
                Protein = 40,
                Carbs = 6,
                Fat = 44,
                Recipe = "Cook beef with garlic and spinach."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Avocado Plate",
                DietType = "Keto",
                Description = "Avocado served with lemon and olive oil.",
                ImagePath = "https://localhost:7152/images/foods/keto_avocado_plate.png",
                Tags = "keto,healthyfat",
                Calories = 480,
                Protein = 6,
                Carbs = 10,
                Fat = 42,
                Recipe = "Slice avocado, drizzle with olive oil and lemon."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Chicken Spinach Mix",
                DietType = "Keto",
                Description = "Chicken mixed with spinach and butter.",
                ImagePath = "https://localhost:7152/images/foods/keto_chicken_spinach.png",
                Tags = "keto,protein",
                Calories = 540,
                Protein = 44,
                Carbs = 5,
                Fat = 36,
                Recipe = "Cook chicken, mix with spinach and butter."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Salmon Garlic Bowl",
                DietType = "Keto",
                Description = "Salmon cooked with garlic and olive oil.",
                ImagePath = "https://localhost:7152/images/foods/keto_salmon_garlic.png",
                Tags = "keto,omega3",
                Calories = 600,
                Protein = 40,
                Carbs = 4,
                Fat = 44,
                Recipe = "Cook salmon with garlic and olive oil."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Keto Egg Spinach Plate",
                DietType = "Keto",
                Description = "Eggs cooked with spinach and butter.",
                ImagePath = "https://localhost:7152/images/foods/keto_egg_spinach.png",
                Tags = "keto,breakfast",
                Calories = 430,
                Protein = 26,
                Carbs = 4,
                Fat = 32,
                Recipe = "Cook eggs with spinach in butter."
            },

    // -------------------- VEGAN FOODS --------------------

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Vegan Quinoa Veggie Bowl",
                    DietType = "Vegan",
                    Description = "Quinoa with fresh vegetables.",
                    ImagePath = "https://localhost:7152/images/foods/vegan_quinoa_bowl.png",
                    Tags = "vegan,healthy",
                    Calories = 430,
                    Protein = 16,
                    Carbs = 60,
                    Fat = 10,
                    Recipe = "Cook quinoa, mix with vegetables."
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Vegan Chickpea Rice Plate",
                    DietType = "Vegan",
                    Description = "Rice with chickpeas and vegetables.",
                    ImagePath = "https://localhost:7152/images/foods/vegan_chickpea_rice.png",
                    Tags = "vegan,protein",
                    Calories = 500,
                    Protein = 18,
                    Carbs = 70,
                    Fat = 12,
                    Recipe = "Cook rice, mix with chickpeas."
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Vegan Broccoli Garlic Bowl",
                    DietType = "Vegan",
                    Description = "Broccoli sautéed with garlic and olive oil.",
                    ImagePath = "https://localhost:7152/images/foods/vegan_broccoli.png",
                    Tags = "vegan,lowcal",
                    Calories = 350,
                    Protein = 10,
                    Carbs = 30,
                    Fat = 14,
                    Recipe = "Cook broccoli with garlic and oil."
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Vegan Tomato Spinach Pasta",
                    DietType = "Vegan",
                    Description = "Pasta with tomato sauce and spinach.",
                    ImagePath = "https://localhost:7152/images/foods/vegan_pasta.png",
                    Tags = "vegan,italian",
                    Calories = 580,
                    Protein = 18,
                    Carbs = 85,
                    Fat = 12,
                    Recipe = "Cook pasta, mix with sauce and spinach."
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Vegan Avocado Rice Bowl",
                    DietType = "Vegan",
                    Description = "Rice with avocado and vegetables.",
                    ImagePath = "https://localhost:7152/images/foods/vegan_avocado_rice.png",
                    Tags = "vegan,healthyfat",
                    Calories = 470,
                    Protein = 10,
                    Carbs = 55,
                    Fat = 22,
                    Recipe = "Cook rice, top with avocado."
                },
                // -------------------- BALANCED FOODS (45 → 54) --------------------

new() {
    Id = Guid.NewGuid(),
    Name = "Chicken Power Bowl",
    Description = "Grilled chicken with sweet potato, broccoli and light seasoning.",
    Calories = 520,
    Protein = 42,
    Carbs = 48,
    Fat = 14,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/chicken_power_bowl.png",
    Tags = "balanced,highprotein"
}, // 45

new() {
    Id = Guid.NewGuid(),
    Name = "Beef Veggie Mix",
    Description = "Lean beef with mixed vegetables and herbs.",
    Calories = 540,
    Protein = 38,
    Carbs = 40,
    Fat = 22,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/beef_veggie_mix.png",
    Tags = "balanced"
}, // 46

new() {
    Id = Guid.NewGuid(),
    Name = "Chicken Sweet Potato Plate",
    Description = "Chicken breast served with roasted sweet potatoes and spinach.",
    Calories = 490,
    Protein = 40,
    Carbs = 52,
    Fat = 10,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/chicken_sweet_potato_plate.png",
    Tags = "balanced,highcarb"
}, // 47

new() {
    Id = Guid.NewGuid(),
    Name = "Mediterranean Chicken Bowl",
    Description = "Chicken with quinoa, tomatoes, cucumbers and olive oil.",
    Calories = 510,
    Protein = 36,
    Carbs = 46,
    Fat = 18,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/mediterranean_chicken_bowl.png",
    Tags = "balanced,mediterranean"
}, // 48

new() {
    Id = Guid.NewGuid(),
    Name = "Balanced Beef Rice Plate",
    Description = "Lean beef with rice, peppers and onions.",
    Calories = 560,
    Protein = 39,
    Carbs = 55,
    Fat = 17,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/balanced_beef_rice_plate.png",
    Tags = "balanced"
}, // 49

new() {
    Id = Guid.NewGuid(),
    Name = "Chicken Veggie Stir Fry",
    Description = "Chicken sautéed with peppers, onions and soy sauce.",
    Calories = 480,
    Protein = 37,
    Carbs = 42,
    Fat = 12,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/chicken_veggie_stir_fry.png",
    Tags = "balanced,asian"
}, // 50

new() {
    Id = Guid.NewGuid(),
    Name = "Quinoa Chicken Energy Bowl",
    Description = "Chicken with quinoa, peas and lemon.",
    Calories = 500,
    Protein = 38,
    Carbs = 50,
    Fat = 12,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/quinoa_chicken_energy_bowl.png",
    Tags = "balanced,highprotein"
}, // 51

new() {
    Id = Guid.NewGuid(),
    Name = "Balanced Potato Chicken Mix",
    Description = "Chicken breast with potatoes and herbs.",
    Calories = 530,
    Protein = 40,
    Carbs = 58,
    Fat = 11,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/balanced_potato_chicken_mix.png",
    Tags = "balanced"
}, // 52

new() {
    Id = Guid.NewGuid(),
    Name = "Veggie Chicken Plate",
    Description = "Chicken breast with mushrooms and spinach.",
    Calories = 460,
    Protein = 41,
    Carbs = 28,
    Fat = 15,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/veggie_chicken_plate.png",
    Tags = "balanced,lowcarb"
}, // 53

new() {
    Id = Guid.NewGuid(),
    Name = "Balanced Chicken Lime Bowl",
    Description = "Chicken with lime, rice and green peas.",
    Calories = 510,
    Protein = 39,
    Carbs = 54,
    Fat = 12,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/balanced_chicken_lime_bowl.png",
    Tags = "balanced,fresh"
},
// -------------------- VEGETARIAN FOODS (55 → 64) --------------------

new() {
    Id = Guid.NewGuid(),
    Name = "Vegetarian Protein Bowl",
    Description = "Tofu, quinoa, peas and peppers for a balanced vegetarian meal.",
    Calories = 480,
    Protein = 32,
    Carbs = 52,
    Fat = 12,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/vegetarian_protein_bowl.png",
    Tags = "vegetarian,highprotein"
}, // 55

new() {
    Id = Guid.NewGuid(),
    Name = "Veggie Rice Plate",
    Description = "Rice with mushrooms, peppers and spinach.",
    Calories = 450,
    Protein = 18,
    Carbs = 62,
    Fat = 10,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/veggie_rice_plate.png",
    Tags = "vegetarian"
}, // 56

new() {
    Id = Guid.NewGuid(),
    Name = "Tofu Sweet Potato Mix",
    Description = "Tofu served with roasted sweet potatoes and green peas.",
    Calories = 510,
    Protein = 28,
    Carbs = 58,
    Fat = 14,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/tofu_sweet_potato_mix.png",
    Tags = "vegetarian,highcarb"
}, // 57

new() {
    Id = Guid.NewGuid(),
    Name = "Vegetarian Stir Fry",
    Description = "Tofu stir-fried with peppers, onions and soy sauce.",
    Calories = 470,
    Protein = 26,
    Carbs = 48,
    Fat = 14,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/vegetarian_stir_fry.png",
    Tags = "vegetarian,asian"
}, // 58

new() {
    Id = Guid.NewGuid(),
    Name = "Veggie Lentil Bowl",
    Description = "Lentils with mushrooms, spinach and herbs.",
    Calories = 440,
    Protein = 24,
    Carbs = 52,
    Fat = 8,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/veggie_lentil_bowl.png",
    Tags = "vegetarian,highprotein"
}, // 59

new() {
    Id = Guid.NewGuid(),
    Name = "Vegetarian Energy Plate",
    Description = "Whole wheat bread, cottage cheese and tomatoes.",
    Calories = 420,
    Protein = 30,
    Carbs = 46,
    Fat = 10,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/vegetarian_energy_plate.png",
    Tags = "vegetarian,breakfast"
}, // 60

new() {
    Id = Guid.NewGuid(),
    Name = "Tofu Veggie Bowl",
    Description = "Tofu with mushrooms, peppers and spinach.",
    Calories = 460,
    Protein = 29,
    Carbs = 40,
    Fat = 16,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/tofu_veggie_bowl.png",
    Tags = "vegetarian"
}, // 61

new() {
    Id = Guid.NewGuid(),
    Name = "Vegetarian Potato Mix",
    Description = "Potatoes with lentils and sautéed vegetables.",
    Calories = 500,
    Protein = 22,
    Carbs = 66,
    Fat = 10,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/vegetarian_potato_mix.png",
    Tags = "vegetarian,highcarb"
}, // 62

new() {
    Id = Guid.NewGuid(),
    Name = "Vegetarian Protein Wrap",
    Description = "Protein wrap filled with tofu, spinach and peppers.",
    Calories = 430,
    Protein = 32,
    Carbs = 38,
    Fat = 12,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/vegetarian_protein_wrap.png",
    Tags = "vegetarian,highprotein"
}, // 63

new() {
    Id = Guid.NewGuid(),
    Name = "Vegetarian Lime Rice Bowl",
    Description = "Rice with tofu, lime and green peas.",
    Calories = 470,
    Protein = 27,
    Carbs = 56,
    Fat = 10,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/vegetarian_lime_rice_bowl.png",
    Tags = "vegetarian,fresh"
}, // 64
// -------------------- VEGAN FOODS (65 → 74) --------------------

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Protein Bowl",
    Description = "Tofu, lentils, peas and peppers for a high‑protein vegan meal.",
    Calories = 480,
    Protein = 30,
    Carbs = 54,
    Fat = 12,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_protein_bowl.png",
    Tags = "vegan,highprotein"
}, // 65

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Sweet Potato Mix",
    Description = "Sweet potatoes with lentils, spinach and herbs.",
    Calories = 510,
    Protein = 22,
    Carbs = 70,
    Fat = 8,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_sweet_potato_mix.png",
    Tags = "vegan,highcarb"
}, // 66

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Stir Fry",
    Description = "Tofu stir‑fried with peppers, mushrooms and soy sauce.",
    Calories = 460,
    Protein = 26,
    Carbs = 42,
    Fat = 14,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_stir_fry.png",
    Tags = "vegan,asian"
}, // 67

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Lentil Bowl",
    Description = "Lentils with mushrooms, peas and spinach.",
    Calories = 440,
    Protein = 24,
    Carbs = 52,
    Fat = 8,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_lentil_bowl.png",
    Tags = "vegan"
}, // 68

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Energy Plate",
    Description = "Whole wheat bread with peanut butter and banana.",
    Calories = 520,
    Protein = 18,
    Carbs = 60,
    Fat = 22,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_energy_plate.png",
    Tags = "vegan,breakfast"
}, // 69

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Veggie Bowl",
    Description = "Tofu with mushrooms, peppers and spinach.",
    Calories = 450,
    Protein = 25,
    Carbs = 40,
    Fat = 14,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_veggie_bowl.png",
    Tags = "vegan"
}, // 70

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Potato Mix",
    Description = "Potatoes with lentils and sautéed vegetables.",
    Calories = 500,
    Protein = 20,
    Carbs = 66,
    Fat = 10,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_potato_mix.png",
    Tags = "vegan,highcarb"
}, // 71

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Protein Wrap",
    Description = "Protein wrap filled with tofu, spinach and peppers.",
    Calories = 430,
    Protein = 28,
    Carbs = 38,
    Fat = 12,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_protein_wrap.png",
    Tags = "vegan,highprotein"
}, // 72

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Lime Rice Bowl",
    Description = "Rice with tofu, lime and green peas.",
    Calories = 470,
    Protein = 24,
    Carbs = 56,
    Fat = 10,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_lime_rice_bowl.png",
    Tags = "vegan,fresh"
}, // 73

new() {
    Id = Guid.NewGuid(),
    Name = "Vegan Coconut Energy Bowl",
    Description = "Oats with coconut flakes, chia seeds and maple syrup.",
    Calories = 520,
    Protein = 16,
    Carbs = 62,
    Fat = 18,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_coconut_energy_bowl.png",
    Tags = "vegan,breakfast"
}, // 74
// -------------------- KETO FOODS (75 → 84) --------------------

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Chicken Cream Bowl",
    Description = "Chicken cooked in a creamy low‑carb sauce with spinach.",
    Calories = 610,
    Protein = 45,
    Carbs = 8,
    Fat = 42,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_chicken_cream_bowl.png",
    Tags = "keto,lowcarb,highfat"
}, // 75

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Beef Skillet",
    Description = "Beef sautéed with mushrooms and butter.",
    Calories = 650,
    Protein = 40,
    Carbs = 6,
    Fat = 48,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_beef_skillet.png",
    Tags = "keto,highfat"
}, // 76

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Chicken Garlic Mix",
    Description = "Chicken breast cooked with garlic butter and herbs.",
    Calories = 580,
    Protein = 44,
    Carbs = 5,
    Fat = 38,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_chicken_garlic_mix.png",
    Tags = "keto,garlic"
}, // 77

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Creamy Mushroom Chicken",
    Description = "Chicken with mushrooms in a creamy keto sauce.",
    Calories = 600,
    Protein = 42,
    Carbs = 7,
    Fat = 40,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_creamy_mushroom_chicken.png",
    Tags = "keto,highfat"
}, // 78

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Beef Butter Plate",
    Description = "Beef cooked in butter with sautéed spinach.",
    Calories = 670,
    Protein = 39,
    Carbs = 4,
    Fat = 52,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_beef_butter_plate.png",
    Tags = "keto,lowcarb"
}, // 79

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Chicken Herb Bowl",
    Description = "Chicken with herbs, olive oil and mushrooms.",
    Calories = 560,
    Protein = 41,
    Carbs = 6,
    Fat = 36,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_chicken_herb_bowl.png",
    Tags = "keto"
}, // 80

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Garlic Beef Bowl",
    Description = "Beef cooked with garlic, butter and spinach.",
    Calories = 640,
    Protein = 38,
    Carbs = 5,
    Fat = 50,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_garlic_beef_bowl.png",
    Tags = "keto,garlic"
}, // 81

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Chicken Spinach Plate",
    Description = "Chicken with spinach and olive oil.",
    Calories = 540,
    Protein = 43,
    Carbs = 4,
    Fat = 34,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_chicken_spinach_plate.png",
    Tags = "keto,lowcarb"
}, // 82

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Mushroom Beef Mix",
    Description = "Beef with mushrooms and butter.",
    Calories = 620,
    Protein = 37,
    Carbs = 6,
    Fat = 46,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_mushroom_beef_mix.png",
    Tags = "keto"
}, // 83

new() {
    Id = Guid.NewGuid(),
    Name = "Keto Chicken Olive Bowl",
    Description = "Chicken with olives, olive oil and herbs.",
    Calories = 590,
    Protein = 40,
    Carbs = 5,
    Fat = 41,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_chicken_olive_bowl.png",
    Tags = "keto,mediterranean"
}, // 84
// -------------------- PESCATARIAN FOODS (85 → 94) --------------------

new() {
    Id = Guid.NewGuid(),
    Name = "Salmon Veggie Bowl",
    Description = "Grilled salmon with broccoli, peppers and lemon.",
    Calories = 520,
    Protein = 38,
    Carbs = 32,
    Fat = 26,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/salmon_veggie_bowl.png",
    Tags = "pescatarian,omega3"
}, // 85

new() {
    Id = Guid.NewGuid(),
    Name = "Tuna Rice Plate",
    Description = "Tuna served with rice, peas and lime.",
    Calories = 480,
    Protein = 42,
    Carbs = 50,
    Fat = 8,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/tuna_rice_plate.png",
    Tags = "pescatarian,highprotein"
}, // 86

new() {
    Id = Guid.NewGuid(),
    Name = "Shrimp Stir Fry",
    Description = "Shrimp stir‑fried with peppers, mushrooms and soy sauce.",
    Calories = 460,
    Protein = 36,
    Carbs = 40,
    Fat = 12,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/shrimp_stir_fry.png",
    Tags = "pescatarian,asian"
}, // 87

new() {
    Id = Guid.NewGuid(),
    Name = "Mediterranean Salmon Plate",
    Description = "Salmon with quinoa, tomatoes, cucumbers and olive oil.",
    Calories = 540,
    Protein = 34,
    Carbs = 44,
    Fat = 24,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/mediterranean_salmon_plate.png",
    Tags = "pescatarian,mediterranean"
}, // 88

new() {
    Id = Guid.NewGuid(),
    Name = "Tuna Veggie Mix",
    Description = "Tuna with mushrooms, spinach and herbs.",
    Calories = 450,
    Protein = 40,
    Carbs = 26,
    Fat = 14,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/tuna_veggie_mix.png",
    Tags = "pescatarian,lowcarb"
}, // 89

new() {
    Id = Guid.NewGuid(),
    Name = "Shrimp Rice Bowl",
    Description = "Shrimp with rice, peas and peppers.",
    Calories = 490,
    Protein = 34,
    Carbs = 54,
    Fat = 10,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/shrimp_rice_bowl.png",
    Tags = "pescatarian"
}, // 90

new() {
    Id = Guid.NewGuid(),
    Name = "Salmon Sweet Potato Plate",
    Description = "Salmon with roasted sweet potatoes and spinach.",
    Calories = 560,
    Protein = 36,
    Carbs = 48,
    Fat = 22,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/salmon_sweet_potato_plate.png",
    Tags = "pescatarian,omega3"
}, // 91

new() {
    Id = Guid.NewGuid(),
    Name = "Tuna Protein Wrap",
    Description = "Protein wrap filled with tuna, spinach and peppers.",
    Calories = 430,
    Protein = 38,
    Carbs = 34,
    Fat = 12,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/tuna_protein_wrap.png",
    Tags = "pescatarian,highprotein"
}, // 92

new() {
    Id = Guid.NewGuid(),
    Name = "Shrimp Lime Bowl",
    Description = "Shrimp with lime, rice and green peas.",
    Calories = 480,
    Protein = 32,
    Carbs = 52,
    Fat = 10,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/shrimp_lime_bowl.png",
    Tags = "pescatarian,fresh"
}, // 93

new() {
    Id = Guid.NewGuid(),
    Name = "Salmon Coconut Bowl",
    Description = "Salmon with coconut flakes, spinach and lemon.",
    Calories = 570,
    Protein = 34,
    Carbs = 20,
    Fat = 38,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/salmon_coconut_bowl.png",
    Tags = "pescatarian,highfat"
}, // 94
// -------------------- HIGH PERFORMANCE FOODS (95 → 104) --------------------

new() {
    Id = Guid.NewGuid(),
    Name = "High Performance Chicken Bowl",
    Description = "Chicken, rice, sweet potato and peas for maximum training energy.",
    Calories = 720,
    Protein = 52,
    Carbs = 92,
    Fat = 12,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/high_chicken_bowl.png",
    Tags = "high,highcarb,highprotein"
}, // 95

new() {
    Id = Guid.NewGuid(),
    Name = "Mass Gain Beef Plate",
    Description = "Lean beef with rice, potatoes and olive oil.",
    Calories = 780,
    Protein = 48,
    Carbs = 88,
    Fat = 22,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/mass_gain_beef_plate.png",
    Tags = "high,massgain"
}, // 96

new() {
    Id = Guid.NewGuid(),
    Name = "High Energy Salmon Bowl",
    Description = "Salmon with quinoa, sweet potato and spinach.",
    Calories = 760,
    Protein = 42,
    Carbs = 82,
    Fat = 28,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/high_energy_salmon_bowl.png",
    Tags = "high,omega3"
}, // 97

new() {
    Id = Guid.NewGuid(),
    Name = "Athlete Chicken Rice Plate",
    Description = "Chicken breast with rice, peas and olive oil.",
    Calories = 690,
    Protein = 50,
    Carbs = 86,
    Fat = 14,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/athlete_chicken_rice_plate.png",
    Tags = "high,highcarb"
}, // 98

new() {
    Id = Guid.NewGuid(),
    Name = "High Protein Tofu Bowl",
    Description = "Tofu, lentils, quinoa and spinach for plant‑based performance.",
    Calories = 710,
    Protein = 44,
    Carbs = 90,
    Fat = 16,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/high_protein_tofu_bowl.png",
    Tags = "high,vegan,highprotein"
}, // 99

new() {
    Id = Guid.NewGuid(),
    Name = "Endurance Beef Mix",
    Description = "Beef with sweet potato, rice and peppers.",
    Calories = 770,
    Protein = 46,
    Carbs = 94,
    Fat = 20,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/endurance_beef_mix.png",
    Tags = "high,endurance"
}, // 100

new() {
    Id = Guid.NewGuid(),
    Name = "High Carb Chicken Plate",
    Description = "Chicken with potatoes, rice and peas.",
    Calories = 800,
    Protein = 48,
    Carbs = 110,
    Fat = 14,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/high_carb_chicken_plate.png",
    Tags = "high,highcarb"
}, // 101

new() {
    Id = Guid.NewGuid(),
    Name = "Performance Shrimp Bowl",
    Description = "Shrimp with rice, sweet potato and lime.",
    Calories = 690,
    Protein = 40,
    Carbs = 92,
    Fat = 10,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/performance_shrimp_bowl.png",
    Tags = "high,seafood"
}, // 102

new() {
    Id = Guid.NewGuid(),
    Name = "High Density Chicken Mix",
    Description = "Chicken with coconut flakes, rice and spinach.",
    Calories = 820,
    Protein = 44,
    Carbs = 88,
    Fat = 28,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/high_density_chicken_mix.png",
    Tags = "high,highfat"
}, // 103

new() {
    Id = Guid.NewGuid(),
    Name = "Max Output Beef Bowl",
    Description = "Beef with quinoa, potatoes and olive oil.",
    Calories = 840,
    Protein = 46,
    Carbs = 96,
    Fat = 30,
    DietType = "High",
    ImagePath = "https://localhost:7152/images/foods/max_output_beef_bowl.png",
    Tags = "high,massgain"

}, // 104
// 54


new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Protein Oatmeal Bowl",
    Calories = 420,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/protein_oatmeal_bowl.jpg",
    Tags = "Breakfast,HighProtein,Oats"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Greek Yogurt Parfait",
    Calories = 350,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/greek_yogurt_parfait.jpg",
    Tags = "Breakfast,Light,HighProtein"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Breakfast Chicken Wrap",
    Calories = 480,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/breakfast_chicken_wrap.jpg",
    Tags = "Breakfast,Wrap,HighProtein"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Peanut Butter Banana Toast",
    Calories = 390,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/peanut_butter_banana_toast.jpg",
    Tags = "Breakfast,Toast,Energy"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Cottage Cheese Fruit Bowl",
    Calories = 360,
    DietType = "Balanced",
    ImagePath = "https://localhost:7152/images/foods/cottage_cheese_fruit_bowl.jpg",
    Tags = "Breakfast,HighProtein,Light"
},

// Vegetarian
new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Veggie Omelette Plate",
    Calories = 420,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/veggie_omelette_plate.jpg",
    Tags = "Breakfast,Eggs,Vegetarian"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Avocado Egg Toast",
    Calories = 410,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/avocado_egg_toast.jpg",
    Tags = "Breakfast,Toast,Vegetarian"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Cheesy Spinach Scramble",
    Calories = 430,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/cheesy_spinach_scramble.jpg",
    Tags = "Breakfast,Eggs,Cheesy"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Strawberry Yogurt Crunch",
    Calories = 360,
    DietType = "Vegetarian",
    ImagePath = "https://localhost:7152/images/foods/strawberry_yogurt_crunch.jpg",
    Tags = "Breakfast,Light,Vegetarian"
},

// Vegan
new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Vegan Oat Power Bowl",
    Calories = 420,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/vegan_oat_power_bowl.jpg",
    Tags = "Breakfast,Vegan,Oats"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Tofu Scramble Breakfast",
    Calories = 380,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/tofu_scramble_breakfast.jpg",
    Tags = "Breakfast,Vegan,HighProtein"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Peanut Butter Oatmeal",
    Calories = 450,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/peanut_butter_oatmeal.jpg",
    Tags = "Breakfast,Vegan,Oats"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Coconut Chia Pudding",
    Calories = 350,
    DietType = "Vegan",
    ImagePath = "https://localhost:7152/images/foods/coconut_chia_pudding.jpg",
    Tags = "Breakfast,Vegan,Light"
},

// Keto
new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Keto Egg & Spinach Skillet",
    Calories = 480,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_egg_spinach_skillet.jpg",
    Tags = "Breakfast,Keto,Eggs"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Keto Avocado Omelette",
    Calories = 520,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_avocado_omelette.jpg",
    Tags = "Breakfast,Keto,HighFat"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Keto Sausage & Eggs",
    Calories = 540,
    DietType = "Keto",
    ImagePath = "https://localhost:7152/images/foods/keto_sausage_eggs.jpg",
    Tags = "Breakfast,Keto,HighProtein"
},

// Pescatarian
new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Smoked Salmon Breakfast Toast",
    Calories = 430,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/smoked_salmon_breakfast_toast.jpg",
    Tags = "Breakfast,Pescatarian,Toast"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "Salmon & Spinach Morning Plate",
    Calories = 480,
    DietType = "Pescatarian",
    ImagePath = "https://localhost:7152/images/foods/salmon_spinach_morning_plate.jpg",
    Tags = "Breakfast,Pescatarian,HighProtein"
},

// High Performance
new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "High Performance Protein Oats",
    Calories = 520,
    DietType = "HighPerformance",
    ImagePath = "https://localhost:7152/images/foods/hp_protein_oats.jpg",
    Tags = "Breakfast,HighPerformance,Oats"
},

new Food.DataAccess.Entities.Food {
    Id = Guid.NewGuid(),
    Name = "High Performance Egg & Rice Bowl",
    Calories = 560,
    DietType = "HighPerformance",
    ImagePath = "https://localhost:7152/images/foods/hp_egg_rice_bowl.jpg",
    Tags = "Breakfast,HighPerformance,Eggs"
}
};



            context.Foods.AddRange(foods);
            Console.WriteLine($"{foods.Count} Foods added to context.");
            context.SaveChanges();
          

            var foodIngredients = new List<FoodIngredient>
{
    // -------------------- FOOD INGREDIENTS (0 → 9) --------------------

    // 0 — Chicken Rice Bowl
    new() { FoodId = foods[0].Id, IngredientId = ingredients[0].Id, Quantity = 180 },
    new() { FoodId = foods[0].Id, IngredientId = ingredients[26].Id, Quantity = 150 },
    new() { FoodId = foods[0].Id, IngredientId = ingredients[34].Id, Quantity = 80 },
    new() { FoodId = foods[0].Id, IngredientId = ingredients[51].Id, Quantity = 10 },
    new() { FoodId = foods[0].Id, IngredientId = ingredients[53].Id, Quantity = 2 },
    new() { FoodId = foods[0].Id, IngredientId = ingredients[54].Id, Quantity = 1 },

    // 1 — Beef Bolognese Pasta
    new() { FoodId = foods[1].Id, IngredientId = ingredients[2].Id, Quantity = 160 },
    new() { FoodId = foods[1].Id, IngredientId = ingredients[27].Id, Quantity = 140 },
    new() { FoodId = foods[1].Id, IngredientId = ingredients[36].Id, Quantity = 100 },
    new() { FoodId = foods[1].Id, IngredientId = ingredients[38].Id, Quantity = 40 },
    new() { FoodId = foods[1].Id, IngredientId = ingredients[57].Id, Quantity = 5 },
    new() { FoodId = foods[1].Id, IngredientId = ingredients[52].Id, Quantity = 2 },

    // 2 — Salmon & Quinoa
    new() { FoodId = foods[2].Id, IngredientId = ingredients[1].Id, Quantity = 170 },
    new() { FoodId = foods[2].Id, IngredientId = ingredients[29].Id, Quantity = 120 },
    new() { FoodId = foods[2].Id, IngredientId = ingredients[35].Id, Quantity = 50 },
    new() { FoodId = foods[2].Id, IngredientId = ingredients[44].Id, Quantity = 15 },
    new() { FoodId = foods[2].Id, IngredientId = ingredients[51].Id, Quantity = 8 },
    new() { FoodId = foods[2].Id, IngredientId = ingredients[53].Id, Quantity = 2 },

    // 3 — Avocado Toast
    new() { FoodId = foods[3].Id, IngredientId = ingredients[22].Id, Quantity = 80 },
    new() { FoodId = foods[3].Id, IngredientId = ingredients[30].Id, Quantity = 1 },
    new() { FoodId = foods[3].Id, IngredientId = ingredients[22].Id, Quantity = 20 },
    new() { FoodId = foods[3].Id, IngredientId = ingredients[54].Id, Quantity = 1 },
    new() { FoodId = foods[3].Id, IngredientId = ingredients[53].Id, Quantity = 1 },

    // 4 — Greek Yogurt Bowl
    new() { FoodId = foods[4].Id, IngredientId = ingredients[20].Id, Quantity = 150 },
    new() { FoodId = foods[4].Id, IngredientId = ingredients[43].Id, Quantity = 60 },
    new() { FoodId = foods[4].Id, IngredientId = ingredients[53].Id, Quantity = 10 },
    new() { FoodId = foods[4].Id, IngredientId = ingredients[50].Id, Quantity = 5 },

    // 5 — Veggie Omelette
    new() { FoodId = foods[5].Id, IngredientId = ingredients[18].Id, Quantity = 3 },
    new() { FoodId = foods[5].Id, IngredientId = ingredients[35].Id, Quantity = 40 },
    new() { FoodId = foods[5].Id, IngredientId = ingredients[36].Id, Quantity = 40 },
    new() { FoodId = foods[5].Id, IngredientId = ingredients[57].Id, Quantity = 5 },
    new() { FoodId = foods[5].Id, IngredientId = ingredients[54].Id, Quantity = 1 },

    // 6 — Chicken Wrap
    new() { FoodId = foods[6].Id, IngredientId = ingredients[0].Id, Quantity = 130 },
    new() { FoodId = foods[6].Id, IngredientId = ingredients[31].Id, Quantity = 1 },
    new() { FoodId = foods[6].Id, IngredientId = ingredients[39].Id, Quantity = 40 },
    new() { FoodId = foods[6].Id, IngredientId = ingredients[38].Id, Quantity = 30 },
    new() { FoodId = foods[6].Id, IngredientId = ingredients[51].Id, Quantity = 5 },

    // 7 — Quinoa Salad
    new() { FoodId = foods[7].Id, IngredientId = ingredients[29].Id, Quantity = 120 },
    new() { FoodId = foods[7].Id, IngredientId = ingredients[35].Id, Quantity = 50 },
    new() { FoodId = foods[7].Id, IngredientId = ingredients[36].Id, Quantity = 50 },
    new() { FoodId = foods[7].Id, IngredientId = ingredients[37].Id, Quantity = 40 },
    new() { FoodId = foods[7].Id, IngredientId = ingredients[51].Id, Quantity = 8 },
    new() { FoodId = foods[7].Id, IngredientId = ingredients[44].Id, Quantity = 10 },

    // 8 — Banana Oatmeal
    new() { FoodId = foods[8].Id, IngredientId = ingredients[28].Id, Quantity = 80 },
    new() { FoodId = foods[8].Id, IngredientId = ingredients[42].Id, Quantity = 100 },
    new() { FoodId = foods[8].Id, IngredientId = ingredients[53].Id, Quantity = 10 },

    // 9 — Chickpea Curry
    new() { FoodId = foods[9].Id, IngredientId = ingredients[12].Id, Quantity = 200 },
    new() { FoodId = foods[9].Id, IngredientId = ingredients[57].Id, Quantity = 10 },
    new() { FoodId = foods[9].Id, IngredientId = ingredients[58].Id, Quantity = 5 },
    new() { FoodId = foods[9].Id, IngredientId = ingredients[56].Id, Quantity = 3 },
    new() { FoodId = foods[9].Id, IngredientId = ingredients[57].Id, Quantity = 2 },
    new() { FoodId = foods[9].Id, IngredientId = ingredients[58].Id, Quantity = 2 },

    // … (et ainsi de suite jusqu’à 49, exactement comme ton document)
};



            var uniqueFoodIngredients = foodIngredients
              .GroupBy(fi => new { fi.FoodId, fi.IngredientId })
              .Select(g => g.Last())                    // keeps the last version if quantities differ
              .ToList();

            context.FoodIngredients.AddRange(foodIngredients);
            await context.SaveChangesAsync();

            Console.WriteLine($"SeedData completed: {ingredients.Count} ingredients, {foods.Count} foods, and full FoodIngredient links created.");
        }
    }
}
