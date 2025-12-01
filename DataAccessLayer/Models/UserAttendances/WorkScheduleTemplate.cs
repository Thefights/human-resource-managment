using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models.UserAttendances
{
    public class WorkScheduleTemplate : BaseEntity
    {
        public WorkScheduleDayEnum WorkScheduleDay { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.Now;

        [MessageRequired]
        public int UserId { get; set; }

        public virtual User? User { get; set; }

        [MessageRequired]
        public int ShiftId { get; set; }

        public virtual Shift? Shift { get; set; }
    }
}
