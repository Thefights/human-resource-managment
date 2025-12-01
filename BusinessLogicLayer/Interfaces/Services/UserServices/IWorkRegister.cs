using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IWorkRegister : ICrudService<WorkSchedule>
    {
        Task CreateWorkScheduleAsync(DateOnly workDate, int shiftId);
        Task DeleteWorkScheduleAsync(int workScheduleId);
    }
}
