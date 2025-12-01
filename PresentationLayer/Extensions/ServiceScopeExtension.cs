using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.ChatServices;
using PresentationLayer.Services;

namespace PresentationLayer.Extensions
{
    public static class ServiceScopeExtension
    {
        public static IServiceCollection AddWebAPIServiceScoped(this IServiceCollection services)
        {
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddHostedService<SendAdminMailBackgroundService>();
            services.AddScoped<IChatHubService, ChatHubService>();
            services.AddHostedService<AutoGeneratePayrollBackgroundService>();
            return services;
        }
    }
}
