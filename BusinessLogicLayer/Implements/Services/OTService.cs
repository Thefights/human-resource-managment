using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Implements.Services
{
    public class OTService(IUnitOfWork _unitOfWork)
            : CrudService<OvertimeRequest>(_unitOfWork, ["User"]), IOTService
    {

        public bool IsValidShift(OvertimeRequest overtimeRequest)
        {
            return overtimeRequest.StartTime < overtimeRequest.EndTime;
        }

        public bool IsValidDate(OvertimeRequest overtimeRequest)
        {
            return overtimeRequest.OverTimeDate >= DateOnly.FromDateTime(DateTime.Now);
        }

        public async Task<bool> HasApprovedOtOnDateAsync(int userId, DateOnly date)
        {
            var overtimeRequests = await GetAllAsync();

            return overtimeRequests.Any(r =>
                r.UserId == userId &&
                r.OverTimeDate == date &&
                r.OvertimeStatus == OvertimeRequestStatusEnum.Approved);
        }
    }
}