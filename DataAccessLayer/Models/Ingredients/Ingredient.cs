using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Dishes;

namespace DataAccessLayer.Models.Ingredients
{
    public class Ingredient : BaseEntityWithImage
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Name { get; set; }

        [MessageRequired]
        [MessageMaxLength(1000)]
        public string? Description { get; set; }

        [NumberPositive]
        public double Quantity { get; set; }

        [MessageRequired]
        public UnitOfMeasureEnum UnitOfMeasure { get; set; }

        [NumberMustBeEqualOrGreaterThan(0.5)]
        public double ExpiryHours { get; set; }

        [MessageRequired]
        public int IngredientCategoryId { get; set; }

        public virtual IngredientCategory? IngredientCategory { get; set; }
        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = [];
        public virtual ICollection<ImportDetail> ImportDetails { get; set; } = [];

        public bool IsExpired()
        {
            var lastImport = ImportDetails
                .OrderBy(id => id.Import?.ImportDate)
                .LastOrDefault();

            if (lastImport?.Import != null)
            {
                return DateTime.Now > lastImport.Import.ImportDate.AddHours(ExpiryHours);
            }
            return false;
        }
    }
}