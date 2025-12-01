using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.ViewComponents
{
    public class DashboardComponentViewComponent
        (ICurrentUserService _currentUserService,
        IUserService _userService)
            : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var user = await _userService.GetByIdAsync(_currentUserService.UserId);
                var dashboardComponent = new Dictionary<string, object>();

                switch (user.Position?.Name?.ToLower())
                {
                    case "manager":
                        dashboardComponent = new Dictionary<string, object>
                        {
                            ["tags-fill+Position"] = "/PositionManagement",
                            ["inboxes-fill+Import"] = "/ImportManagement",

                            ["person-gear+Employee"] = new Dictionary<string, string>
                            {
                                ["Information"] = "/EmployeeInformationManagement",
                                ["Salary"] = "/EmployeeSalaryManagement",
                                ["Attendance"] = "/EmployeeAttendanceManagement"
                            },
                            ["cup-hot-fill+Menu"] = new Dictionary<string, string>
                            {
                                ["Dish Category"] = "/DishCategoryManagement",
                                ["Dish"] = "/DishManagement",
                                ["Ingredient Category"] = "/IngredientCategoryManagement",
                                ["Ingredient"] = "/IngredientManagement"
                            },
                            ["calendar-week+Schedule"] = new Dictionary<string, string>
                            {
                                ["Shift"] = "/ShiftManagement",
                                ["Overtime Request"] = "/OvertimeRequestManagement",
                                ["Work Schedule Template"] = "/WorkScheduleTemplateManagement",
                                ["Work Schedule"] = "/WorkScheduleManagement",
                            }
                        };
                        return View(dashboardComponent);
                    case "waiter":
                        dashboardComponent.Add("clipboard-check+Booking", "/BookingManagement");
                        break;
                    case "marketing":
                        dashboardComponent.Add("pen+Blog", "/BlogManagement");
                        dashboardComponent.Add("bar-chart-fill+Statistic", "/Dashboard/Statistic");
                        break;
                    case "chef":
                        dashboardComponent.Add("clipboard-check+View Booking", "/Booking");
                        dashboardComponent.Add("clipboard-check+View Recipes", "/DishManagement");
                        break;
                    default:
                        return View(dashboardComponent);
                }

                dashboardComponent.Add("calendar-week+View Work Schedule", "/WorkSchedule");
                dashboardComponent.Add("calendar-plus+Register Work Time", "/WorkSchedule/RegisterWorkTime");
                dashboardComponent.Add("clock-history+Register OT", "/WorkSchedule/RegisterOT");

                return View(dashboardComponent);
            }
            catch
            {
                return View(new Dictionary<string, object>());
            }
        }
    }
}
