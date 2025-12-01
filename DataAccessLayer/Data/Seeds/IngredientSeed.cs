using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Ingredients;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class IngredientSeed
    {
        public static DataBuilder GenerateIngredientCategorySeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<IngredientCategory>
            {
                new IngredientCategory { Id = 1, Name = "Vegetables" },
                new IngredientCategory { Id = 2, Name = "Meats" },
                new IngredientCategory { Id = 3, Name = "Spices" },
                new IngredientCategory { Id = 4, Name = "Seafood" },
                new IngredientCategory { Id = 5, Name = "Condiments" }
            };

            return entityBuilder.HasData(entities);
        }

        public static DataBuilder GenerateIngredientSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Ingredient>
            {
                new Ingredient
                {
                    Id = 1,
                    Name = "Carrot",
                    Description = "Fresh orange carrot, high in beta-carotene.",
                    Quantity = 20.0,
                    UnitOfMeasure = UnitOfMeasureEnum.Kilogram,
                    ExpiryHours = 72,
                    IngredientCategoryId = 1,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                },
                new Ingredient
                {
                    Id = 2,
                    Name = "Chicken Breast",
                    Description = "Boneless chicken breast, suitable for grilling.",
                    Quantity = 15.0,
                    UnitOfMeasure = UnitOfMeasureEnum.Kilogram,
                    ExpiryHours = 48,
                    IngredientCategoryId = 2,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                },
                new Ingredient
                {
                    Id = 3,
                    Name = "Black Pepper",
                    Description = "Ground black pepper for seasoning.",
                    Quantity = 5.0,
                    UnitOfMeasure = UnitOfMeasureEnum.Gram,
                    ExpiryHours = 720,
                    IngredientCategoryId = 3,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                },
                new Ingredient
                {
                    Id = 4,
                    Name = "Shrimp",
                    Description = "Fresh medium-sized shrimp from local farms.",
                    Quantity = 10.0,
                    UnitOfMeasure = UnitOfMeasureEnum.Kilogram,
                    ExpiryHours = 36,
                    IngredientCategoryId = 4,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                },
                new Ingredient
                {
                    Id = 5,
                    Name = "Soy Sauce",
                    Description = "Traditional fermented soy sauce.",
                    Quantity = 25.0,
                    UnitOfMeasure = UnitOfMeasureEnum.Liter,
                    ExpiryHours = 720,
                    IngredientCategoryId = 5,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
