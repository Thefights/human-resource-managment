using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.BookingServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Bookings;

namespace BusinessLogicLayer.Implements.Services.BookingServices
{
    public class TableService(IUnitOfWork _unitOfWork) : CrudService<Table>
        (_unitOfWork),
        ITableService
    {
    }
}
