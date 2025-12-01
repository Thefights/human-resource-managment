using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Models.UserAttendances;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class ShiftManagementController(IShiftService shiftService) : CrudController<Shift>(shiftService)
    {
        public override async Task<IActionResult> PostCreate(Shift shift, IFormFile? file = null)
        {
            if (!shiftService.IsValidShift(shift))
            {
                TempData["error"] = "Shift start time must be before end time.";
                await this.SetViewDataForCreateAsync(shift);
                return View(viewCreateName, shift);
            }
            return await base.PostCreate(shift, file);
        }

        public override async Task<IActionResult> PostEdit(Shift shift, IFormFile? file = null)
        {
            if (!shiftService.IsValidShift(shift))
            {
                TempData["error"] = "Shift start time must be before end time.";
                await this.SetViewDataForUpdateAsync(shift);
                return View(viewEditName, shift);
            }
            return await base.PostEdit(shift, file);
        }
    }
}