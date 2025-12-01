using BusinessLogicLayer.Interfaces.Services;
using GuestPresentationLayer.Services;

namespace GuestPresentationLayer.Extensions
{
    public static class ServiceScopeExtension
    {
        public static IServiceCollection AddWebAPIServiceScoped(this IServiceCollection services)
        {
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            return services;
        }
    }
}
