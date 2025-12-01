using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.DTOs.PayrollDTO;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.UserSalaries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class EmployeeSalaryManagement(IPayRollService payrollService)
        : CrudController<Payroll, PayrollFilterDTO>(payrollService)
    {
        protected override Task SetViewDataForUpdateAsync(Payroll? entity = null)
        {
            var payrollStatusList = Enum.GetValues(typeof(PayrollStatusEnum))
                .Cast<PayrollStatusEnum>()
                .Select(g => new SelectListItem
                {
                    Value = ((int)g).ToString(),
                    Text = g.ToString()
                }).ToList();

            ViewData["PayrollStatus"] = new SelectList(payrollStatusList, "Value", "Text", entity?.PayRollStatus.ToString());

            return base.SetViewDataForUpdateAsync(entity);
        }

        public override async Task<IActionResult> GetEdit(int id)
        {
            var entity = await payrollService.GetByIdAsync(id);
            if (entity == null)
            {
                return NotFound();
            }

            var existingAllowanceTypes = entity.Allowances.Select(a => a.AllowanceType).ToHashSet();
            foreach (AllowanceTypeEnum type in Enum.GetValues(typeof(AllowanceTypeEnum)))
            {
                if (!existingAllowanceTypes.Contains(type))
                {
                    entity.Allowances.Add(new Allowance
                    {
                        AllowanceType = type,
                        AllowanceAmount = 0,
                        PayrollId = entity.Id
                    });
                }
            }

            var existingDeductionTypes = entity.Deductions.Select(d => d.DeductionType).ToHashSet();
            foreach (DeductionTypeEnum type in Enum.GetValues(typeof(DeductionTypeEnum)))
            {
                if (!existingDeductionTypes.Contains(type))
                {
                    entity.Deductions.Add(new Deduction
                    {
                        DeductionType = type,
                        DeductionAmount = 0,
                        PayrollId = entity.Id
                    });
                }
            }

            await SetViewDataForUpdateAsync(entity);

            var dto = new PayrollUpdateDTO
            {
                Id = entity.Id,
                RefNumber = entity.RefNumber,
                SalaryPerHour = entity.SalaryPerHour,
                PayRollStatus = (int)entity.PayRollStatus,

                Allowances = entity.Allowances.Select(a => new AllowanceDTO
                {
                    AllowanceType = (int)a.AllowanceType,
                    AllowanceAmount = a.AllowanceAmount,
                    IsChecked = a.AllowanceAmount > 0
                }).ToList(),

                Deductions = entity.Deductions.Select(d => new DeductionDTO
                {
                    DeductionType = (int)d.DeductionType,
                    DeductionAmount = d.DeductionAmount,
                    IsChecked = d.DeductionAmount > 0
                }).ToList()
            };

            return View(viewEditName, dto);
        }

        [HttpPost]
        public async Task<IActionResult> EditWithDto(PayrollUpdateDTO dto)
        {
            var entity = await payrollService.GetByIdAsync(dto.Id);
            if (entity == null) return NotFound();

            entity.RefNumber = dto.RefNumber;
            entity.SalaryPerHour = dto.SalaryPerHour;
            entity.PayRollStatus = (PayrollStatusEnum)dto.PayRollStatus;

            foreach (var updatedAllowance in dto.Allowances)
            {
                var allowanceType = (AllowanceTypeEnum)updatedAllowance.AllowanceType;

                var originAllowance = entity.Allowances
                    .FirstOrDefault(a => a.AllowanceType == allowanceType);

                if (originAllowance != null)
                {
                    originAllowance.AllowanceAmount = updatedAllowance.IsChecked
                        ? updatedAllowance.AllowanceAmount
                        : 0;
                }
                else if (updatedAllowance.IsChecked)
                {
                    entity.Allowances.Add(new Allowance
                    {
                        AllowanceType = allowanceType,
                        AllowanceAmount = updatedAllowance.AllowanceAmount,
                        PayrollId = entity.Id
                    });
                }
            }

            foreach (var updatedDeduction in dto.Deductions)
            {
                var deductionType = (DeductionTypeEnum)updatedDeduction.DeductionType;

                var originDeduction = entity.Deductions
                    .FirstOrDefault(d => d.DeductionType == deductionType);

                if (originDeduction != null)
                {
                    originDeduction.DeductionAmount = updatedDeduction.IsChecked
                        ? updatedDeduction.DeductionAmount
                        : 0;
                }
                else if (updatedDeduction.IsChecked)
                {
                    entity.Deductions.Add(new Deduction
                    {
                        DeductionType = deductionType,
                        DeductionAmount = updatedDeduction.DeductionAmount,
                        PayrollId = entity.Id
                    });
                }
            }

            return await base.PostEdit(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CalculateAll()
        {
            await payrollService.CalculateAllTaxesAsync();
            await payrollService.CalculateAllHoursOfWorkAsync();
            await payrollService.CalculateAllOvertimeAmountsAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}