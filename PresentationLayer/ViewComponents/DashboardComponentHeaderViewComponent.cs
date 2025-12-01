using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.ViewComponents
{
    public class DashboardComponentHeaderViewComponent
        (IUserService _userService)
            : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var user = await _userService.GetCurrentUserProfileAsync();
                ViewData["CountUnreadMessages"] = user.GetCountUnreadMessages();
                return View(new DashboardComponentHeaderDTO
                {
                    UserImage = user.Image,
                    UserName = user.Name,
                    UserEmail = user.Email
                });
            }
            catch
            {
                return View(new DashboardComponentHeaderDTO());
            }
        }
    }
}
