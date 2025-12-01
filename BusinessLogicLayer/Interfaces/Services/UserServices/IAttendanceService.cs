using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IAttendanceService : ICrudService<Attendance>;
}
