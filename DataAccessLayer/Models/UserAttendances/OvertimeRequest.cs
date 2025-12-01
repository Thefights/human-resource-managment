using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models.UserAttendances
{
    public class OvertimeRequest : BaseEntity
    {
        [MessageRequired]
        public DateOnly OverTimeDate { get; set; }

        [MessageRequired]
        public TimeOnly StartTime { get; set; }

        [MessageRequired]
        public TimeOnly EndTime { get; set; }

        [MessageRequired]
        [MessageMaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        [MessageRequired]
        public int UserId { get; set; }

        public virtual User? User { get; set; }

        public OvertimeRequestStatusEnum OvertimeStatus { get; set; } = OvertimeRequestStatusEnum.Pending;
    }
}
