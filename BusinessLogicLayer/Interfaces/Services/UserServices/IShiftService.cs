using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IShiftService : ICrudService<Shift>
    {
        public bool IsValidShift(Shift shift);
    }
}
