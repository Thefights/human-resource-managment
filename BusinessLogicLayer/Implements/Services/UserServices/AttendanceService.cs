using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class AttendanceService(IUnitOfWork _unitOfWork)
        : CrudService<Attendance>(_unitOfWork, ["User"]), IAttendanceService;
}
