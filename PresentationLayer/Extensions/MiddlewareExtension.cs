using PresentationLayer.Filters;

namespace PresentationLayer.Extensions
{
    public static class MiddlewareExtension
    {
        public static IServiceCollection AddMiddlewareServices(this IServiceCollection services)
        {
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add<CustomExceptionFilter>();
            }).AddRazorOptions(options =>
            {
                options.ViewLocationFormats.Add("/{0}.cshtml");
            });
            return services;
        }

        public static WebApplication UseMiddlewareServices(this WebApplication app)
        {
            app.UseStatusCodePagesWithReExecute("/ErrorPage/Error", "?statusCode={0}");
            return app;
        }
    }
}
