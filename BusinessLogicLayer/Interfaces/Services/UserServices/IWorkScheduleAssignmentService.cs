using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IWorkScheduleAssignmentService : ICrudService<WorkScheduleAssignment>
    {
        public Task<int> DeleteByWorkScheduleIdAsync(int id);
    }
}
