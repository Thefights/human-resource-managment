using BusinessLogicLayer.Commons;
using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.ChatServices;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using BusinessLogicLayer.Utils;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class EmployeeInformationManagement(
        IUserService userService,
        IPositionService positionService,
        IPayRollService payRollService,
        IConversationService conversationService,
        AppConfiguration _configuration)
            : CrudController<User, UserFilterDTO>(userService, _configuration)
    {
        [HttpPost]
        public async Task<ActionResult> ResendPassword(int id)
        {
            await userService.ResendPasswordAsync(id);

            var user = await userService.GetByIdAsync(id);
            await SetViewDataForUpdateAsync(user);
            return View("Edit", user);
        }

        protected override async Task SetViewDataForCreateAsync(User? entity = null)
        {
            var position = await positionService.GetAllAsync();
            ViewBag.Positions = new SelectList(position, "Id", "Name");

            var genderList = Enum.GetValues(typeof(GenderEnum))
                .Cast<GenderEnum>()
                .Select(g => new SelectListItem
                {
                    Value = ((int)g).ToString(),
                    Text = g.ToString()
                }).ToList();

            ViewBag.Genders = genderList;
        }

        protected override async Task SetViewDataForUpdateAsync(User? entity = null)
        {
            var position = await positionService.GetAllAsync();
            ViewBag.Positions = new SelectList(position, "Id", "Name");

            var genderList = Enum.GetValues(typeof(GenderEnum))
                .Cast<GenderEnum>()
                .Select(g => new SelectListItem
                {
                    Value = ((int)g).ToString(),
                    Text = g.ToString()
                }).ToList();

            ViewBag.Genders = genderList;

            var userStatusList = Enum.GetValues(typeof(UserStatusEnum))
                .Cast<UserStatusEnum>()
                .Select(g => new SelectListItem
                {
                    Value = ((int)g).ToString(),
                    Text = g.ToString()
                }).ToList();

            ViewBag.UserStatuss = userStatusList;
        }

        public override async Task<IActionResult> PostCreate(User entity, IFormFile? file = null)
        {
            var user = await userService.GetByEmailAsync(entity.Email!);
            if (user != null)
            {
                throw new DataConflictException(typeof(User), nameof(entity.Email));
            }

            if (!string.IsNullOrEmpty(entity.Password))
            {
                entity.Password = CryptoUtil.EncryptPassword(entity.Password);
            }

            entity.HireDate = DateOnly.FromDateTime(DateTime.Today);

            var result = await base.PostCreate(entity, file);

            if (result is RedirectToActionResult)
            {
                await payRollService.CreatePayrollBaseUserAsync(entity);
                await conversationService.AddUserToConversationBasedOnRoleAsync(entity.Id);
            }

            return result;

        }
    }
}