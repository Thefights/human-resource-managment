using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;

namespace DataAccessLayer.Models.Dishes
{
    public class DishCategory : BaseEntity
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Name { get; set; }

        public virtual ICollection<Dish> Dishes { get; set; } = [];
    }
}