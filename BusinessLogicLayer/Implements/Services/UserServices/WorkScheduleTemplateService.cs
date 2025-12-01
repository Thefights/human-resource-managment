using System.Globalization;
using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class WorkScheduleTemplateService(IUnitOfWork _unitOfWork)
        : CrudService<WorkScheduleTemplate>(_unitOfWork, ["User", "Shift"]), IWorkScheduleTemplateService
    {
        public async Task GenerateFromTemplateAsync(int year, int weekNumber)
        {
            var templateRepo = _unitOfWork.Repository<WorkScheduleTemplate>();
            var scheduleRepo = _unitOfWork.Repository<WorkSchedule>();

            var templates = await templateRepo.GetAllAsync();
            if (templates == null || !templates.Any())
                return;

            var generatedSchedules = new List<WorkSchedule>();

            foreach (var template in templates)
            {
                var dayOfWeek = (DayOfWeek)template.WorkScheduleDay;

                var workDate = ISOWeek
                    .ToDateTime(year, weekNumber, DayOfWeek.Monday)
                    .AddDays((int)dayOfWeek - (int)DayOfWeek.Monday);

                var schedule = new WorkSchedule
                {
                    UserId = template.UserId,
                    ShiftId = template.ShiftId,
                    WorkDate = DateOnly.FromDateTime(workDate)
                };

                generatedSchedules.Add(schedule);
            }

            foreach (var schedule in generatedSchedules)
            {
                await scheduleRepo.AddAsync(schedule);
            }

            await _unitOfWork.SaveChangeAsync();
        }

    }
}
