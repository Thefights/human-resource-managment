using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models.Bookings
{
    [Index(nameof(Number), IsUnique = true)]
    public class Table : AuditableEntity
    {
        [NumberPositive]
        public int Number { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; } = [];
    }
}
