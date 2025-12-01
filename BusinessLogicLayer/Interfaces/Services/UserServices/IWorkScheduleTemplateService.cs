using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IWorkScheduleTemplateService : ICrudService<WorkScheduleTemplate>
    {
        Task GenerateFromTemplateAsync(int year, int weekNumber);
    }
}
