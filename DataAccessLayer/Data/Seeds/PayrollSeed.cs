using DataAccessLayer.Models.UserSalaries;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class PayrollSeed
    {
        public static DataBuilder GeneratePayrollSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Payroll>
            {
                new Payroll
                {
                    Id = 1,
                    RefNumber = "PR-20240501",
                    DateFrom = new DateOnly(2024, 4, 1),
                    DateTo = new DateOnly(2024, 4, 30),
                    SalaryPerHour = 15.50,
                    HoursOfWork = 160,
                    CreatedAt = new DateTime(2024, 5, 1),
                    UserId = 1
                },
                new Payroll
                {
                    Id = 2,
                    RefNumber = "PR-20240502",
                    DateFrom = new DateOnly(2024, 4, 1),
                    DateTo = new DateOnly(2024, 4, 30),
                    SalaryPerHour = 20.00,
                    HoursOfWork = 150,
                    CreatedAt = new DateTime(2024, 5, 2),
                    UserId = 2
                },
                new Payroll
                {
                    Id = 3,
                    RefNumber = "PR-20240503",
                    DateFrom = new DateOnly(2024, 4, 1),
                    DateTo = new DateOnly(2024, 4, 30),
                    SalaryPerHour = 18.75,
                    HoursOfWork = 140,
                    CreatedAt = new DateTime(2024, 5, 3),
                    UserId = 3
                },
                new Payroll
                {
                    Id = 4,
                    RefNumber = "PR-20240504",
                    DateFrom = new DateOnly(2024, 4, 1),
                    DateTo = new DateOnly(2024, 4, 30),
                    SalaryPerHour = 22.00,
                    HoursOfWork = 170,
                    CreatedAt = new DateTime(2024, 5, 4),
                    UserId = 4
                }
            };

            return entityBuilder.HasData(entities);
        }

        public static DataBuilder GenerateDeductionSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Deduction>
            {
                new Deduction
                {
                    Id = 1,
                    DeductionAmount = 50.00,
                    PayrollId = 1
                },
                new Deduction
                {
                    Id = 2,
                    DeductionAmount = 30.00,
                    PayrollId = 2
                },
                new Deduction
                {
                    Id = 3,
                    DeductionAmount = 20.00,
                    PayrollId = 3
                },
                new Deduction
                {
                    Id = 4,
                    DeductionAmount = 40.00,
                    PayrollId = 4
                }
            };
            return entityBuilder.HasData(entities);
        }

        public static DataBuilder GenerateAllowanceSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Allowance>
            {
                new Allowance
                {
                    Id = 1,
                    AllowanceAmount = 200.00,
                    PayrollId = 1
                },
                new Allowance
                {
                    Id = 2,
                    AllowanceAmount = 150.00,
                    PayrollId = 2
                },
                new Allowance
                {
                    Id = 3,
                    AllowanceAmount = 100.00,
                    PayrollId = 3
                },
                new Allowance
                {
                    Id = 4,
                    AllowanceAmount = 250.00,
                    PayrollId = 4
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
