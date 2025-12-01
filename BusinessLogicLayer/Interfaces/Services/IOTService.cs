using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Interfaces.Services
{
    public interface IOTService : ICrudService<OvertimeRequest>
    {
        public bool IsValidShift(OvertimeRequest overtimeRequest);
        public bool IsValidDate(OvertimeRequest overtimeRequest);
        public Task<bool> HasApprovedOtOnDateAsync(int userId, DateOnly date);
    }
}
