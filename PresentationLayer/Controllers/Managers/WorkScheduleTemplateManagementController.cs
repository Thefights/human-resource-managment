using BusinessLogicLayer.Commons.Filters;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Models.UserAttendances;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class WorkScheduleTemplateManagementController(
        IWorkScheduleTemplateService _workScheduleTemplateService,
        IUserService _userService,
        IShiftService _shiftService,
        IWorkScheduleService _workScheduleService)
        : CrudController<WorkScheduleTemplate, FilterDTO>(_workScheduleTemplateService)
    {
        protected override async Task SetViewDataForCreateAsync(WorkScheduleTemplate? entity = null)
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
            var model = new WorkScheduleTemplate();
            await SetViewDataForCreateAsync(model);
            return View("Create", model);
        }

        [HttpPost("[controller]/Create")]
        public override async Task<IActionResult> PostCreate(WorkScheduleTemplate entity, IFormFile? file = null)
        {
            if (!ModelState.IsValid)
            {
                await SetViewDataForCreateAsync(entity);
                return View(viewCreateName, entity);
            }

            await _workScheduleTemplateService.CreateAsync(entity);

            TempData["success"] = $"Template created successfully.";
            return RedirectToAction(nameof(Index));
        }

        protected override async Task SetViewDataForUpdateAsync(WorkScheduleTemplate? entity = null)
        {
            var allUsers = await _userService.GetAllAsync();
            var shifts = await _shiftService.GetAllAsync();

            ViewData["Users"] = new SelectList(allUsers, "Id", "Name", entity?.UserId);
            ViewData["Shifts"] = new SelectList(shifts, "Id", "Name", entity?.ShiftId);
        }

        [HttpPost("[controller]/Delete")]
        public override async Task<IActionResult> Delete(int id)
        {
            await _workScheduleTemplateService.DeleteAsync(id);
            TempData["success"] = "Template was successfully deleted.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> CreateFromTemplate(int id)
        {
            var template = await _workScheduleTemplateService.GetByIdAsync(id);
            if (template == null) return NotFound();

            ViewBag.TemplateId = id;
            return View("CreateFromTemplate");
        }

        [HttpPost]
        public async Task<IActionResult> GenerateFromTemplate(int templateId, int year, int weekNumber)
        {
            var template = await _workScheduleTemplateService.GetByIdAsync(templateId);
            if (template == null)
            {
                TempData["error"] = "Template not found.";
                return RedirectToAction(nameof(Index));
            }
            var jan1 = new DateTime(year, 1, 1);
            var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
            var firstMonday = jan1.AddDays(daysOffset);
            var weekStartDate = firstMonday.AddDays((weekNumber - 1) * 7);

            var workDateTime = weekStartDate.AddDays((int)template.WorkScheduleDay);
            var workDate = DateOnly.FromDateTime(workDateTime);

            var schedule = new WorkSchedule
            {
                UserId = template.UserId,
                ShiftId = template.ShiftId,
                WorkDate = workDate
            };

            await _workScheduleService.CreateAsync(schedule);

            TempData["success"] = "The work schedule has been created successfully.";
            return RedirectToAction("Index", "WorkScheduleManagement");
        }

    }
}
