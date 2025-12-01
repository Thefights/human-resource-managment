using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class WorkScheduleService(IUnitOfWork _unitOfWork)
        : CrudService<WorkSchedule>(_unitOfWork, ["User", "Shift"]), IWorkScheduleService
    {
        public async Task<List<User>> GetAllUsersWithWorkScheduleToday()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var workSchedules = await _unitOfWork.Repository<WorkSchedule>()
                .GetAllAsync(ws => ws.WorkDate == today, includes: ["User"]);

            var users = workSchedules
                .Where(ws => ws.User != null)
                .Select(ws => ws.User!)
                .Distinct()
                .ToList();

            return users;
        }

        public async Task<List<WorkSchedule>> GetWorkSchedulesForUserAsync(int userId, int? year = null, int? week = null)
        {
            var currentYear = year ?? DateTime.Now.Year;
            var currentWeek = week ?? System.Globalization.ISOWeek.GetWeekOfYear(DateTime.Today);

            // Calculate week start and end dates
            var jan1 = new DateTime(currentYear, 1, 1);
            var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
            var firstMonday = jan1.AddDays(daysOffset);
            var weekStartDate = firstMonday.AddDays((currentWeek - 1) * 7);
            var weekEndDate = weekStartDate.AddDays(6);

            var startDateOnly = DateOnly.FromDateTime(weekStartDate);
            var endDateOnly = DateOnly.FromDateTime(weekEndDate);

            var workSchedules = await _unitOfWork.Repository<WorkSchedule>()
                .GetAllAsync(
                    ws => ws.UserId == userId && 
                          ws.WorkDate.HasValue && 
                          ws.WorkDate.Value >= startDateOnly && 
                          ws.WorkDate.Value <= endDateOnly,
                    includes: ["User", "Shift"]
                );

            return workSchedules.OrderBy(ws => ws.WorkDate).ToList();
        }

        public async Task<List<WorkSchedule>> GetWorkSchedulesForWeekAsync(int? year = null, int? week = null)
        {
            var currentYear = year ?? DateTime.Now.Year;
            var currentWeek = week ?? System.Globalization.ISOWeek.GetWeekOfYear(DateTime.Today);

            // Calculate week start and end dates
            var jan1 = new DateTime(currentYear, 1, 1);
            var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
            var firstMonday = jan1.AddDays(daysOffset);
            var weekStartDate = firstMonday.AddDays((currentWeek - 1) * 7);
            var weekEndDate = weekStartDate.AddDays(6);

            var startDateOnly = DateOnly.FromDateTime(weekStartDate);
            var endDateOnly = DateOnly.FromDateTime(weekEndDate);

            var workSchedules = await _unitOfWork.Repository<WorkSchedule>()
                .GetAllAsync(
                    ws => ws.WorkDate.HasValue && 
                          ws.WorkDate.Value >= startDateOnly && 
                          ws.WorkDate.Value <= endDateOnly,
                    includes: ["User", "Shift"]
                );

            return workSchedules.OrderBy(ws => ws.WorkDate).ThenBy(ws => ws.User!.Name).ToList();
        }
    }
}
