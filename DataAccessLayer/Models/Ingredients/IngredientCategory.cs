using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;

namespace DataAccessLayer.Models.Ingredients
{
    public class IngredientCategory : BaseEntity
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Name { get; set; }

        public virtual ICollection<Ingredient> Ingredients { get; set; } = [];
    }
}