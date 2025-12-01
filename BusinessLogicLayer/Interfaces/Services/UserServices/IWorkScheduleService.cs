using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IWorkScheduleService : ICrudService<WorkSchedule>
    {
        Task<List<User>> GetAllUsersWithWorkScheduleToday();
        Task<List<WorkSchedule>> GetWorkSchedulesForUserAsync(int userId, int? year = null, int? week = null);
        Task<List<WorkSchedule>> GetWorkSchedulesForWeekAsync(int? year = null, int? week = null);
    }
}
