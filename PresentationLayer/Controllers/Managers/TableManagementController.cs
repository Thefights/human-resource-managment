using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services.BookingServices;
using DataAccessLayer.Models.Bookings;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class TableManagementController(ITableService _tableService) : CrudController<Table, TableFilterDTO>(_tableService)
    {

    }
}
