using BusinessLogicLayer.Commons;
using PresentationLayer.Extensions;

namespace PresentationLayer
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

        public static async Task<WebApplication> UseWebAPIServices(this WebApplication app)
        {
            await app.UseDefaultServices();
            app.UseMiddlewareServices();
            app.UseSecurityServices();
            app.UseSignalRServices();
            return app;
        }
    }
}
