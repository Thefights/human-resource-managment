using BusinessLogicLayer.Commons.Filters;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Models.UserAttendances;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class WorkScheduleManagementController(
        IWorkScheduleService _workScheduleService,
        IUserService _userService,
        IShiftService _shiftService,
        IWorkScheduleAssignmentService _workScheduleAssignmentService)
        : CrudController<WorkSchedule, FilterDTO>(_workScheduleService)
    {


        protected override async Task SetViewDataForCreateAsync(WorkSchedule? entity = null)
        {
            var allUsers = await _userService.GetAllAsync();
            var staffUsers = allUsers
                .Where(u => u.Position != null
                         && !u.Position.Name!.Equals("Manager", StringComparison.OrdinalIgnoreCase))
                .ToList();
            var shifts = await _shiftService.GetAllAsync();
            ViewData["Users"] = new SelectList(staffUsers, "Id", "Name", entity?.UserId);
            ViewData["Shifts"] = new SelectList(shifts, "Id", "Name", entity?.ShiftId);
        }

        [HttpGet("[controller]/Create")]
        public override async Task<IActionResult> GetCreate()
        {
            var model = new WorkSchedule();
            await SetViewDataForCreateAsync(model);
            return View("Create", model);
        }

        [HttpPost("[controller]/Create")]
        public override async Task<IActionResult> PostCreate(WorkSchedule entity, IFormFile? file = null)
        {
            if (!ModelState.IsValid)
            {
                await SetViewDataForCreateAsync(entity);
                return View(viewCreateName, entity);
            }

            await _workScheduleService.CreateAsync(entity);

            var assignment = new WorkScheduleAssignment
            {
                AssignById = entity.UserId,
                WorkScheduleId = entity.Id,
            };

            await _workScheduleAssignmentService.CreateAsync(assignment);

            TempData["success"] = $"The schedule has been created successfully.";
            return RedirectToAction(nameof(Index));
        }

        protected override async Task SetViewDataForUpdateAsync(WorkSchedule? entity = null)
        {
            var users = await _userService.GetAllAsync();
            var shifts = await _shiftService.GetAllAsync();

            ViewData["Users"] = new SelectList(users, "Id", "Name", entity.User.Id);
            ViewData["Shifts"] = new SelectList(shifts, "Id", "Name", entity?.ShiftId);
        }


        [HttpPost("[controller]/Delete")]
        public override async Task<IActionResult> Delete(int id)
        {
            await _workScheduleAssignmentService.DeleteByWorkScheduleIdAsync(id);
            await _workScheduleService.DeleteAsync(id);

            TempData["success"] = "Workschedule deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
