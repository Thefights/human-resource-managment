using BusinessLogicLayer.Commons;

namespace PresentationLayer.Extensions
{
    public static class SecurityExtension
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services, AppConfiguration configuration)
        {
            return services;
        }

        public static WebApplication UseSecurityServices(this WebApplication app)
        {
            app.UseAuthentication();
            app.UseAuthorization();

            return app;
        }
    }
}
