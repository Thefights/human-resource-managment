using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class PositionService(IUnitOfWork _unitOfWork)
        : CrudService<Position>(_unitOfWork, [nameof(Position.PositionPermissions)]),
            IPositionService;
}
