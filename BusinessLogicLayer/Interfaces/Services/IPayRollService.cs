using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.Users;
using DataAccessLayer.Models.UserSalaries;

namespace BusinessLogicLayer.Interfaces.Services
{
    public interface IPayRollService : ICrudService<Payroll>
    {
        public Task CalculateAllTaxesAsync();
        public Task AutoGeneratePayroll();
        public Task CalculateAllHoursOfWorkAsync();
        public Task CreatePayrollBaseUserAsync(User user);
        public Task CalculateAllOvertimeAmountsAsync();
    }
}
