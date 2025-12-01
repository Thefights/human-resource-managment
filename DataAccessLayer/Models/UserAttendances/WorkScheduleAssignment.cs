using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Models.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models.UserAttendances
{
    public class WorkScheduleAssignment : BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? AssignById { get; set; }

        public int? WorkScheduleId { get; set; }

        public virtual WorkSchedule? WorkSchedule { get; set; }

        [ForeignKey("AssignById")]
        public virtual User? AssignBy { get; set; }
    }
}
