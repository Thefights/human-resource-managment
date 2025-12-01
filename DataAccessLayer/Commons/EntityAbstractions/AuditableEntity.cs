using System.ComponentModel.DataAnnotations.Schema;
using DataAccessLayer.Commons.EntityAnnotations;

namespace DataAccessLayer.Commons.EntityAbstractions
{
    public abstract class AuditableEntity : BaseEntity
    {
        public DateTime CreationDate { get; set; } = DateTime.Now;

        public DateTime? ModificationDate { get; set; } = null;

        public DateTime? DeletionDate { get; set; } = null;

        public bool IsDeleted { get; set; } = false;
    }

    public abstract class AuditableEntityWithImage : AuditableEntity, IHasImage
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        [Column(Order = 2)]
        public string? Image { get; set; }
    }
}
