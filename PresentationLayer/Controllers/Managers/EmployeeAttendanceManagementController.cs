using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.UserAttendances;
using Gridify;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;
using System.Globalization;

namespace PresentationLayer.Controllers.Managers
{
    public class EmployeeAttendanceManagementController(IAttendanceService _attendanceService, IWorkScheduleService _workScheduleService)
        : CrudController<Attendance, EmployeeAttendanceFilterDTO>(_attendanceService)
    {
        private static DateTime GetDateFromWeek(int year, int weekNumber)
        {
            var jan1 = new DateTime(year, 1, 1);
            var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
            var firstMonday = jan1.AddDays(daysOffset);
            var cal = CultureInfo.CurrentCulture.Calendar;
            var firstWeek = cal.GetWeekOfYear(jan1, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            if (firstWeek <= 1)
            {
                weekNumber -= 1;
            }

            return firstMonday.AddDays(weekNumber * 7);
        }

        protected override async Task SetViewDataForGetAllAsync(Paging<Attendance> paging, EmployeeAttendanceFilterDTO filterDTO)
        {
            var logTypes = new List<SelectListItem>
            {
                new SelectListItem { Text = "All", Value = "" },
                new SelectListItem { Text = "Check In", Value = AttendanceLogTypeEnum.CheckIn.ToString() },
                new SelectListItem { Text = "Check Out", Value = AttendanceLogTypeEnum.CheckOut.ToString() },
            };

            ViewData["LogTypes"] = new SelectList(logTypes, "Value", "Text", filterDTO.LogType?.ToString());
            ViewData["CurrentLogType"] = filterDTO.LogType?.ToString();
            ViewData["CurrentName"] = filterDTO.Name;

            await base.SetViewDataForGetAllAsync(paging, filterDTO);
        }

        protected override async Task SetViewDataForCreateAsync(Attendance? entity = null)
        {
            var usersWithScheduleToday = await _workScheduleService.GetAllUsersWithWorkScheduleToday();

            ViewData["Users"] = new SelectList(usersWithScheduleToday, "Id", "Name");
            ViewData["TodayDate"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");

            var logTypes = new List<SelectListItem>
            {
                new SelectListItem { Text = "Check In", Value = AttendanceLogTypeEnum.CheckIn.ToString() },
                new SelectListItem { Text = "Check Out", Value = AttendanceLogTypeEnum.CheckOut.ToString() },
            };
            ViewData["LogTypes"] = new SelectList(logTypes, "Value", "Text");
        }

        protected override async Task SetViewDataForUpdateAsync(Attendance? entity = null)
        {
            var usersWithScheduleToday = await _workScheduleService.GetAllUsersWithWorkScheduleToday();

            ViewData["Users"] = new SelectList(usersWithScheduleToday, "Id", "Name", entity?.UserId);

            var logTypes = new List<SelectListItem>
            {
                new SelectListItem { Text = "Check In", Value = AttendanceLogTypeEnum.CheckIn.ToString() },
                new SelectListItem { Text = "Check Out", Value = AttendanceLogTypeEnum.CheckOut.ToString() },
            };
            ViewData["LogTypes"] = new SelectList(logTypes, "Value", "Text", entity?.LogType.ToString());
        }

        public override async Task<IActionResult> Index(EmployeeAttendanceFilterDTO filterDTO)
        {
            if (!filterDTO.MinLogTime.HasValue && !filterDTO.MaxLogTime.HasValue &&
                !filterDTO.Year.HasValue && !filterDTO.WeekNumber.HasValue && !filterDTO.SelectedDate.HasValue)
            {
                var today = DateTime.Today;
                filterDTO.MinLogTime = today;
                filterDTO.MaxLogTime = today.AddDays(1).AddSeconds(-1);
            }
            else if (filterDTO.SelectedDate.HasValue)
            {
                var selectedDay = filterDTO.SelectedDate.Value.Date;
                filterDTO.MinLogTime = selectedDay;
                filterDTO.MaxLogTime = selectedDay.AddDays(1).AddSeconds(-1);
            }
            else if (filterDTO.Year.HasValue && filterDTO.WeekNumber.HasValue)
            {
                var weekStartDate = GetDateFromWeek(filterDTO.Year.Value, filterDTO.WeekNumber.Value);
                filterDTO.MinLogTime = weekStartDate;
                filterDTO.MaxLogTime = weekStartDate.AddDays(6).AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            return await base.Index(filterDTO);
        }
    }
}
