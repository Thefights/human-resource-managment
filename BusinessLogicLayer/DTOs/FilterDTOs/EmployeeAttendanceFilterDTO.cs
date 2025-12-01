using BusinessLogicLayer.Commons.Filters;

namespace BusinessLogicLayer.DTOs
{
    public class EmployeeAttendanceFilterDTO : FilterDTO
    {
        [FilterField(FilterOperationEnum.Contains, TargetField: "User.Name")]
        public string? Name { get; set; }

        [FilterField(FilterOperationEnum.Equal)]
        public string? LogType { get; set; }

        [FilterField(FilterOperationEnum.GreaterThanOrEqual, "LogTime")]
        public DateTime? MinLogTime { get; set; }

        [FilterField(FilterOperationEnum.LessThanOrEqual, "LogTime")]
        public DateTime? MaxLogTime { get; set; }

        public int? Year { get; set; }

        public int? WeekNumber { get; set; }

        public DateTime? SelectedDate { get; set; }
    }
}
