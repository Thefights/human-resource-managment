using DataAccessLayer.Models.Dishes;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class DishSeed
    {
        public static DataBuilder GenerateDishCategorySeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<DishCategory>
            {
                new DishCategory { Id = 1, Name = "Main Dishes" },
                new DishCategory { Id = 2, Name = "Vegetarian" },
                new DishCategory { Id = 3, Name = "Appetizers" },
                new DishCategory { Id = 4, Name = "Desserts" },
                new DishCategory { Id = 5, Name = "Beverages" }
            };

            return entityBuilder.HasData(entities);
        }

        public static DataBuilder GenerateDishSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Dish>
            {
                new Dish
                {
                    Id = 1,
                    Name = "Grilled Chicken",
                    Price = 75.0,
                    Description = "Delicious grilled chicken served with vegetables.",
                    DishCategoryId = 1,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    CreationDate = new DateTime(2024, 1, 10)
                },
                new Dish
                {
                    Id = 2,
                    Name = "Pho Bo",
                    Price = 80.0,
                    Description = "Vietnamese beef noodle soup.",
                    DishCategoryId = 1,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    CreationDate = new DateTime(2024, 1, 11)
                },
                new Dish
                {
                    Id = 3,
                    Name = "Vegetarian Spring Rolls",
                    Price = 45.0,
                    Description = "Crispy spring rolls with vegetables and tofu.",
                    DishCategoryId = 2,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    CreationDate = new DateTime(2024, 1, 12)
                },
                new Dish
                {
                    Id = 4,
                    Name = "Banh Mi",
                    Price = 60.0,
                    Description = "Vietnamese sandwich with pork and pickled vegetables.",
                    DishCategoryId = 1,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    CreationDate = new DateTime(2024, 1, 13)
                },
                new Dish
                {
                    Id = 5,
                    Name = "Tofu Stir-Fry",
                    Price = 50.0,
                    Description = "Stir-fried tofu with mixed vegetables in soy sauce.",
                    DishCategoryId = 2,
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    CreationDate = new DateTime(2024, 1, 14)
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
