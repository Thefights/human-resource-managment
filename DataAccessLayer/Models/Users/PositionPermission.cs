using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;

namespace DataAccessLayer.Models.Users
{
    public class PositionPermission : BaseEntity
    {
        [MessageRequired]
        [MessageMaxLength(100)]
        public string? PermittedRoute { get; set; }

        public bool CanWrite { get; set; } = false;

        [MessageRequired]
        public int PositionId { get; set; }

        public virtual Position? Position { get; set; }
    }
}