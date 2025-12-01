using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;

namespace DataAccessLayer.Models.UserSalaries
{
    public class Deduction : BaseEntity
    {
        public DeductionTypeEnum DeductionType { get; set; } = DeductionTypeEnum.Others;

        [NumberPositive]
        public double DeductionAmount { get; set; }

        [MessageRequired]
        public int PayrollId { get; set; }

        public virtual Payroll? Payroll { get; set; }
    }
}