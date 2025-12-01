using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Models.Bookings;

namespace DataAccessLayer.Models.Dishes
{
    public class Dish : AuditableEntityWithImage
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Name { get; set; }

        [NumberMustBeEqualOrGreaterThan(0.1)]
        public double Price { get; set; }

        [MessageRequired]
        [MessageMaxLength(1000)]
        public string? Description { get; set; }

        [MessageRequired]
        public int DishCategoryId { get; set; }

        public virtual DishCategory? DishCategory { get; set; }
        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = [];
        public virtual ICollection<BookingDetail> BookingDetails { get; set; } = [];

        public bool IsCookable() => RecipeIngredients.All(ri => ri.IngredientQuantity <= ri.Ingredient?.Quantity);

        public double GetTotalQuantitySold() => BookingDetails.Sum(bd => bd.Quantity);
        public double GetTotalRevenue() => BookingDetails.Sum(bd => bd.GetTotalPrice());

        public void ReduceTheIngredientQuantity()
        {
            foreach (var recipeIngredient in RecipeIngredients)
            {
                var ingredient = recipeIngredient.Ingredient;
                if (ingredient != null)
                {
                    ingredient.Quantity -= recipeIngredient.IngredientQuantity;
                }
            }
        }
    }
}