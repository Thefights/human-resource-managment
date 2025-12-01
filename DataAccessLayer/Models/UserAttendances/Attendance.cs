using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models.UserAttendances
{
    public class Attendance : BaseEntity
    {
        public AttendanceLogTypeEnum LogType { get; set; } = AttendanceLogTypeEnum.Unknown;

        public DateTime LogTime { get; set; } = DateTime.Now;

        [MessageRequired]
        public int UserId { get; set; }

        public virtual User? User { get; set; }
    }
}