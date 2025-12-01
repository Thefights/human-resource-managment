using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Models.Ingredients;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models.Dishes
{
    [PrimaryKey(nameof(DishId), nameof(IngredientId))]
    public class RecipeIngredient : Entity
    {
        [MessageRequired]
        public int DishId { get; set; }
        public virtual Dish? Dish { get; set; }

        [MessageRequired]
        public int IngredientId { get; set; }
        public virtual Ingredient? Ingredient { get; set; }

        [NumberMustBeEqualOrGreaterThan(0.1)]
        public double IngredientQuantity { get; set; }
    }
}