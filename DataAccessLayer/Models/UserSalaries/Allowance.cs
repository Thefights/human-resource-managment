using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;

namespace DataAccessLayer.Models.UserSalaries
{
    public class Allowance : BaseEntity
    {
        public AllowanceTypeEnum AllowanceType { get; set; } = AllowanceTypeEnum.Others;

        [NumberPositive]
        public double AllowanceAmount { get; set; }

        [MessageRequired]
        public int PayrollId { get; set; }

        public virtual Payroll? Payroll { get; set; }
    }
}