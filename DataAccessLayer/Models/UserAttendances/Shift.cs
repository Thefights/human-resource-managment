using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;

namespace DataAccessLayer.Models.UserAttendances
{
    public class Shift : BaseEntity
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [MessageRequired]
        [MessageMaxLength(1000)]
        public string? Description { get; set; }

        [MessageRequired]
        public TimeOnly StartTime { get; set; }

        [MessageRequired]
        public TimeOnly EndTime { get; set; }

        public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = [];
        public virtual ICollection<WorkScheduleTemplate> WorkScheduleTemplates { get; set; } = [];
    }
}
