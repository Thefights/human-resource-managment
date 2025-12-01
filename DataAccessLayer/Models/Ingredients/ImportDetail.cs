using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models.Ingredients
{
    [PrimaryKey(nameof(ImportId), nameof(IngredientId))]
    public class ImportDetail : Entity
    {
        [MessageRequired]
        public int ImportId { get; set; }
        public virtual Import? Import { get; set; }

        [MessageRequired]
        public int IngredientId { get; set; }
        public virtual Ingredient? Ingredient { get; set; }

        [NumberMustBeEqualOrGreaterThan(0.1)]
        public double Quantity { get; set; }

        [NumberPositive]
        public double UnitPrice { get; set; }

        public double GetTotalPrice() => Quantity * UnitPrice;
    }
}