using BusinessLogicLayer.Commons;
using BusinessLogicLayer.Implements.Services;
using BusinessLogicLayer.Implements.Services.BookingServices;
using BusinessLogicLayer.Implements.Services.ChatServices;
using BusinessLogicLayer.Implements.Services.DishIngredientServices;
using BusinessLogicLayer.Implements.Services.UserServices;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.BookingServices;
using BusinessLogicLayer.Interfaces.Services.ChatServices;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using BusinessLogicLayer.Interfaces.Services.ImportServices;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogicLayer.Extensions
{
    public static class ServiceScopeExtension
    {
        public static IServiceCollection AddServiceScoped(this IServiceCollection services)
        {
            services.AddTransient<IEmailSender, EmailSender>();

            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IBlogService, BlogService>();
            services.AddScoped<IStatisticService, StatisticService>();
            services.AddScoped<IWorkRegister, WorkRegisterService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IWorkScheduleService, WorkScheduleService>();
            services.AddScoped<IShiftService, ShiftService>();
            services.AddScoped<IOTService, OTService>();

            services.AddScoped<IDishService, DishService>();
            services.AddScoped<IDishCategoryService, DishCategoryService>();
            services.AddScoped<IIngredientCategoryService, IngredientCategoryService>();
            services.AddScoped<IIngredientService, IngredientService>();
            services.AddScoped<IImportService, ImportService>();
            services.AddScoped<IRecipeIngredientService, RecipeIngredientService>();

            services.AddScoped<ITableService, TableService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IPayRollService, PayRollService>();
            services.AddScoped<IWorkScheduleAssignmentService, WorkScheduleAssignmentService>();
            services.AddScoped<IWorkScheduleTemplateService, WorkScheduleTemplateService>();


            services.AddScoped<IConversationService, ConversationService>();
            services.AddScoped<IMessageService, MessageService>();

            return services;
        }
    }
}
