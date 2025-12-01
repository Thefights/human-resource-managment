using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Staff
{
    public class WorkScheduleController(
        IOTService oTService, 
        ICurrentUserService currentUserService, 
        IWorkRegister workRegisterService, 
        IWorkScheduleService workScheduleService,
        IUnitOfWork unitOfWork) : CrudController<OvertimeRequest>(oTService)
    {
        [HttpGet]
        public async Task<IActionResult> Index(int? year, int? week)
        {
            var currentYear = year ?? DateTime.Now.Year;
            var currentWeek = week ?? System.Globalization.ISOWeek.GetWeekOfYear(DateTime.Today);
            
            var workSchedules = await workScheduleService.GetWorkSchedulesForUserAsync(
                currentUserService.UserId, currentYear, currentWeek);

            ViewData["CurrentYear"] = currentYear;
            ViewData["CurrentWeek"] = currentWeek;
            ViewData["UserId"] = currentUserService.UserId;

            return View(workSchedules);
        }

        [HttpGet]
        public IActionResult RegisterOT()
        {

            var model = new OvertimeRequest
            {
                OverTimeDate = DateOnly.FromDateTime(DateTime.Today),
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterOT(OvertimeRequest entity)
        {
            entity.UserId = currentUserService.UserId;

            if (!ModelState.IsValid)
            {
                TempData["error"] = "Invalid model";
                return View("RegisterOT", entity);
            }

            else if (await oTService.HasApprovedOtOnDateAsync(entity.UserId, entity.OverTimeDate))
            {
                TempData["error"] = "You already have an approved OT request for this date.";
                return View("RegisterOT", entity);
            }

            else if (!oTService.IsValidShift(entity))
            {
                TempData["error"] = "OT start time must be before end time.";
                return View("RegisterOT", entity);
            }
            else if (!oTService.IsValidDate(entity))
            {
                TempData["error"] = "OT date cannot be in the past.";
                return View("RegisterOT", entity);
            }

            await oTService.CreateAsync(entity);
            TempData["success"] = "OT request submitted successfully.";

            return RedirectToAction("RegisterOT");
        }
        [HttpGet]

        public async Task<IActionResult> RegisterWorkTime()
        {
            var userId = currentUserService.UserId;
            var workSchedules = await unitOfWork.Repository<WorkSchedule>()
                .GetAllAsync(ws => ws.UserId == userId, includes: new[] { "Shift", "User" });
            return View(workSchedules);
        }

        [HttpGet]
        public async Task<IActionResult> CreateWorkSchedule()
        {
            ViewBag.Shifts = await unitOfWork.Repository<Shift>().GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateWorkSchedule(WorkSchedule workSchedule)
        {
            workSchedule.UserId = currentUserService.UserId;

            if (!ModelState.IsValid)
            {
                ViewBag.Shifts = await unitOfWork.Repository<Shift>().GetAllAsync();
                TempData["error"] = "Please fill in all required information correctly.";
                return View(workSchedule);
            }

            try
            {
                await workRegisterService.CreateWorkScheduleAsync(workSchedule.WorkDate!.Value, workSchedule.ShiftId);
                TempData["success"] = "Work shift registration successful!";
                return RedirectToAction("RegisterWorkTime");
            }
            catch (Exception ex)
            {
                ViewBag.Shifts = await unitOfWork.Repository<Shift>().GetAllAsync();
                TempData["error"] = ex.Message;
                return View(workSchedule);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteWorkSchedule(int id)
        {
            try
            {
                await workRegisterService.DeleteWorkScheduleAsync(id);
                TempData["success"] = "Work schedule has been cancelled!";
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
            }
            return RedirectToAction("RegisterWorkTime");
        }
    }
}
