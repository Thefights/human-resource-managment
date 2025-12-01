using DataAccessLayer.Models.Dishes;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class RecipeIngredientSeed
    {
        public static DataBuilder GenerateRecipeIngredientSeed(this EntityTypeBuilder entityBuilder)
        {
            var recipeIngredients = new List<RecipeIngredient>
            {
                new RecipeIngredient { DishId = 1, IngredientId = 1, IngredientQuantity = 0.5 },
                new RecipeIngredient { DishId = 1, IngredientId = 5, IngredientQuantity = 0.05 },
                new RecipeIngredient { DishId = 1, IngredientId = 3, IngredientQuantity = 2 },

                new RecipeIngredient { DishId = 2, IngredientId = 2, IngredientQuantity = 1.0 },
                new RecipeIngredient { DishId = 2, IngredientId = 5, IngredientQuantity = 0.1 },
                new RecipeIngredient { DishId = 2, IngredientId = 3, IngredientQuantity = 3 },

                new RecipeIngredient { DishId = 3, IngredientId = 4, IngredientQuantity = 0.8 },
                new RecipeIngredient { DishId = 3, IngredientId = 5, IngredientQuantity = 0.05 },
                new RecipeIngredient { DishId = 3, IngredientId = 3, IngredientQuantity = 2 },

                new RecipeIngredient { DishId = 4, IngredientId = 1, IngredientQuantity = 0.3 },
                new RecipeIngredient { DishId = 4, IngredientId = 3, IngredientQuantity = 1.5 },

                new RecipeIngredient { DishId = 5, IngredientId = 4, IngredientQuantity = 0.6 },
                new RecipeIngredient { DishId = 5, IngredientId = 5, IngredientQuantity = 0.07 },
                new RecipeIngredient { DishId = 5, IngredientId = 3, IngredientQuantity = 2.5 },
            };

            return entityBuilder.HasData(recipeIngredients);
        }
    }
}
