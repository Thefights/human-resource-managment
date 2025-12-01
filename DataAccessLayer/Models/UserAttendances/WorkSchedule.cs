using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models.UserAttendances
{
    public class WorkSchedule : BaseEntity
    {
        [MessageRequired]
        public DateOnly? WorkDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [MessageRequired]
        public int UserId { get; set; }

        [MessageRequired]
        public int ShiftId { get; set; }

        public virtual User? User { get; set; }

        public virtual Shift? Shift { get; set; }

        public virtual ICollection<WorkScheduleAssignment> WorkScheduleAssignments { get; set; } = [];
    }
}