using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class ShiftService(IUnitOfWork _unitOfWork) : CrudService<Shift>(_unitOfWork), IShiftService
    {
        public bool IsValidShift(Shift shift)
        {
            return shift.StartTime < shift.EndTime;
        }
    }
}