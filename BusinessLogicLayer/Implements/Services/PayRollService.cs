using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;
using DataAccessLayer.Models.Users;
using DataAccessLayer.Models.UserSalaries;

namespace BusinessLogicLayer.Implements.Services
{
    public class PayRollService(
        IUnitOfWork _unitOfWork
    ) : CrudService<Payroll>(_unitOfWork, ["User", "Allowances", "Deductions"]), IPayRollService
    {
        private async Task CalculateHoursOfWorkByIdAsync(int payrollId)
        {
            var payroll = await GetByIdAsync(payrollId);
            if (payroll == null)
            {
                throw new DataNotFoundException(typeof(Payroll), payrollId);
            }
            var attendances = await _unitOfWork.Repository<Attendance>()
                .GetAllAsync(a => a.UserId == payroll.UserId &&
                                  a.LogTime >= payroll.DateFrom.ToDateTime(new TimeOnly(0, 0)) &&
                                  a.LogTime <= payroll.DateTo.ToDateTime(new TimeOnly(23, 59)));
            double totalHours = 0;
            for (int i = 0; i < attendances.Count - 1; i++)
            {
                if (attendances[i].LogType == AttendanceLogTypeEnum.CheckIn &&
                    attendances[i + 1].LogType == AttendanceLogTypeEnum.CheckOut)
                {
                    totalHours += (attendances[i + 1].LogTime - attendances[i].LogTime).TotalHours;
                    i++;
                }
            }
            payroll.HoursOfWork = totalHours;
            await UpdateAsync(payroll);
        }

        public async Task CalculateAllHoursOfWorkAsync()
        {
            var payrolls = await GetAllAsync();
            foreach (var payroll in payrolls)
            {
                await CalculateHoursOfWorkByIdAsync(payroll.Id);
            }
        }

        private async Task CalculateTaxByIdAsync(int payrollId)
        {
            var payroll = await GetByIdAsync(payrollId);
            if (payroll == null)
            {
                throw new DataNotFoundException(typeof(Payroll), payrollId);
            }
            double taxableIncome = payroll.GetBaseSalary() + payroll.GetTotalAllowanceAmount();
            double taxAmount = CalculateVietnamPersonalIncomeTax(taxableIncome);
            payroll.TotalTax = taxAmount;
            await UpdateAsync(payroll);
        }

        public async Task CalculateAllTaxesAsync()
        {
            var payrolls = await GetAllAsync();
            foreach (var payroll in payrolls)
            {
                await CalculateTaxByIdAsync(payroll.Id);
            }
        }

        private double CalculateVietnamPersonalIncomeTax(double income)
        {
            double tax = 0;
            double[] brackets = { 0, 5000000, 10000000, 18000000, 32000000, 52000000, 80000000 };
            double[] rates = { 0.05, 0.10, 0.15, 0.20, 0.25, 0.30, 0.35 };

            for (int i = brackets.Length - 1; i >= 0; i--)
            {
                if (income > brackets[i])
                {
                    tax += (income - brackets[i]) * rates[i];
                    income = brackets[i];
                }
            }
            return tax;
        }

        public async Task AutoGeneratePayroll()
        {
            var users = await _unitOfWork.Repository<User>().GetAllAsync();
            var payrolls = await GetAllAsync();
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            foreach (var user in users)
            {
                var lastPayroll = payrolls
                    .Where(p => p.UserId == user.Id)
                    .OrderByDescending(p => p.DateTo)
                    .FirstOrDefault();

                DateOnly dateFrom;

                if (lastPayroll != null)
                {
                    if (lastPayroll.DateTo >= today)
                        continue;

                    dateFrom = lastPayroll.DateTo.AddDays(1);
                }
                else
                {
                    dateFrom = new DateOnly(today.Year, today.Month, 1);
                }

                var dateTo = dateFrom.AddDays(29);

                if (lastPayroll == null)
                {
                    continue;
                }

                var payroll = new Payroll
                {
                    RefNumber = $"PR-{user.Id}-{dateFrom:yyyyMMdd}",
                    UserId = user.Id,
                    DateFrom = dateFrom,
                    DateTo = dateTo,
                    SalaryPerHour = lastPayroll.SalaryPerHour,
                };

                await CreateAsync(payroll);
            }
        }

        public async Task CreatePayrollBaseUserAsync(User user)
        {
            var payrolls = await GetAllAsync();

            var maxDate = payrolls.Max(p => p.DateTo);

            var lastPayrolls = payrolls
                .Where(p => p.DateTo == maxDate)
                .ToList();

            var dateFrom = lastPayrolls.FirstOrDefault()?.DateFrom;
            var dateTo = lastPayrolls.FirstOrDefault()?.DateTo;

            var payroll = new Payroll
            {
                RefNumber = $"PR-{user.Id}-{dateFrom:yyyyMMdd}",
                UserId = user.Id,
                DateFrom = (DateOnly)dateFrom,
                DateTo = (DateOnly)dateTo,
            };
            await CreateAsync(payroll);
        }

        private async Task CalculateOvertimeAmountByIdAsync(int payrollId)
        {
            var payroll = await GetByIdAsync(payrollId);

            var overtimeRequests = await _unitOfWork.Repository<OvertimeRequest>().GetAllAsync(o => o.UserId == payroll.UserId);

            var validOvertimeRequests = overtimeRequests
                .Where(o => o.OverTimeDate >= payroll.DateFrom && o.OverTimeDate <= payroll.DateTo &&
                            o.OvertimeStatus == OvertimeRequestStatusEnum.Approved)
                .ToList();

            var totalOvertimeHours = 0;

            foreach (var request in validOvertimeRequests)
            {
                var startTime = request.StartTime.ToTimeSpan();
                var endTime = request.EndTime.ToTimeSpan();
                totalOvertimeHours += (int)(endTime - startTime).TotalHours;
            }

            var overtimeAmount = totalOvertimeHours * payroll.SalaryPerHour * 1.5;

            payroll.OvertimeAmount = overtimeAmount;
            await UpdateAsync(payroll);
        }

        public async Task CalculateAllOvertimeAmountsAsync()
        {
            var payrolls = await GetAllAsync();
            foreach (var payroll in payrolls)
            {
                await CalculateOvertimeAmountByIdAsync(payroll.Id);
            }
        }
    }
}