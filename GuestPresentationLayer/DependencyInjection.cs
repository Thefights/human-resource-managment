using BusinessLogicLayer.Commons;
using GuestPresentationLayer.Extensions;
using PresentationLayer.Extensions;

namespace GuestPresentationLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddWebAPIServices(this IServiceCollection services, AppConfiguration configuration)
        {
            services.AddDefaultServices();
            services.AddMiddlewareServices();
            services.AddSecurityServices(configuration);
            services.AddWebAPIServiceScoped();
            services.AddSignalRServices();
            return services;
        }

        public static WebApplication UseWebAPIServices(this WebApplication app)
        {
            app.UseDefaultServices();
            app.UseMiddlewareServices();
            app.UseSecurityServices();
            app.UseSignalRServices();
            return app;
        }
    }
}
