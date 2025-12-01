using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccessLayer.Commons.EntityAnnotations;

namespace DataAccessLayer.Commons.EntityAbstractions
{
    public abstract class BaseEntity : Entity
    {
        [Key]
        [Column(Order = 1)]
        public int Id { get; set; }
    }

    public abstract class BaseEntityWithImage : BaseEntity, IHasImage
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        [Column(Order = 2)]
        public string? Image { get; set; }
    }
}
