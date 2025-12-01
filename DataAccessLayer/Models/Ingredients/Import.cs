using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models.Ingredients
{
    public class Import : BaseEntity
    {
        public DateTime ImportDate { get; set; } = DateTime.Now;

        [MessageRequired]
        [MessageMaxLength(255)]
        public string? SupplierName { get; set; }

        [MessageRequired]
        [MessageMaxLength(1000)]
        public string? Note { get; set; }

        [MessageRequired]
        public int UserId { get; set; }

        public virtual User? User { get; set; }
        public virtual ICollection<ImportDetail> ImportDetails { get; set; } = [];

        public double GetTotalImportQuantity() => ImportDetails.Sum(id => id.Quantity);
        public double GetTotalImportPrice() => ImportDetails.Sum(id => id.GetTotalPrice());
    }
}