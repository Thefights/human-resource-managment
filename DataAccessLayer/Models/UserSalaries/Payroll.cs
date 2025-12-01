using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models.UserSalaries
{
    [Index(nameof(RefNumber), IsUnique = true)]
    public class Payroll : BaseEntity
    {
        [MessageMaxLength(50)]
        public string? RefNumber { get; set; }

        public DateOnly DateFrom { get; set; }

        public DateOnly DateTo { get; set; }

        public PayrollStatusEnum PayRollStatus { get; set; } = PayrollStatusEnum.Pending;

        [NumberPositive]
        public double SalaryPerHour { get; set; }

        [NumberPositive]
        public double TotalTax { get; set; }

        [NumberPositive]
        public double OvertimeAmount { get; set; }

        [NumberPositive]
        public double HoursOfWork { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [MessageRequired]
        public int UserId { get; set; }

        public virtual User? User { get; set; }

        public virtual ICollection<Allowance> Allowances { get; set; } = [];
        public virtual ICollection<Deduction> Deductions { get; set; } = [];

        public double GetBaseSalary() => SalaryPerHour * HoursOfWork;
        public double GetTotalAllowanceAmount() => Allowances.Sum(allowance => allowance.AllowanceAmount);
        public double GetTotalDeductionAmount() => Deductions.Sum(deduction => deduction.DeductionAmount);
        public double GetFinalSalary() => GetBaseSalary() + GetTotalAllowanceAmount() - GetTotalDeductionAmount() - TotalTax + OvertimeAmount;
    }
}