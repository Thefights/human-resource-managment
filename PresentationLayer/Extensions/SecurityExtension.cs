using BusinessLogicLayer.Commons;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

namespace PresentationLayer.Extensions
{
    public static class SecurityExtension
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services, AppConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            })
            .AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
            {
                options.ClientId = configuration.GoogleConfig.ClientId;
                options.ClientSecret = configuration.GoogleConfig.ClientSecret;
                options.Events.OnRemoteFailure = context =>
                {
                    context.Response.Redirect("/Auth/Login?error=Google authentication failed. Please try again or use email login.");
                    context.HandleResponse();
                    return Task.CompletedTask;
                };
            });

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
