using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    public class DashboardController(IUserService _userService,
        IStatisticService _statisticService) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userService.GetCurrentUserProfileAsync();
            return View(user);
        }

        public async Task<IActionResult> Statistic(int month, int year)
        {
            month = month == 0 ? DateTime.Now.Month : month;
            year = year == 0 ? DateTime.Now.Year : year;

            ViewData["Month"] = month;
            ViewData["Year"] = year;

            GetStatisticDTO getStatisticDTO = new()
            {
                TotalBookingsThisMonth = await _statisticService.GetTotalBookingsThisMonth(),
                TotalBookingDishesThisMonth = await _statisticService.GetTotalBookingDishesThisMonth(),
                TotalBookingRevenuesThisMonth = await _statisticService.GetTotalBookingRevenuesThisMonth(),
                TotalBlogsThisMonth = await _statisticService.GetTotalBlogsThisMonth(),

                MonthlyBookings = await _statisticService.GetMonthlyBookings(year),
                MonthlyBookingDishes = await _statisticService.GetMonthlyBookingDishes(year),
                MonthlyBookingRevenues = await _statisticService.GetMonthlyBookingRevenues(year),
                BookingDishesByMonthSeparatedByCategory = await _statisticService.GetBookingDishesByMonthSeparatedByCategory(month, year),

                RecentBookings = await _statisticService.GetRecentBookings()
            };

            return View(getStatisticDTO);
        }
    }
}
