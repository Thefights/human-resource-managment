
using GuestPresentationLayer.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GuestPresentationLayer.Extensions
{
    public static class MiddlewareExtension
    {
        public static IServiceCollection AddMiddlewareServices(this IServiceCollection services)
        {
            services
                .AddRazorPages(options =>
                {
                    var tempDataFactory = services.BuildServiceProvider().GetRequiredService<ITempDataDictionaryFactory>();
                    options.Conventions.ConfigureFilter(new CustomExceptionFilter(tempDataFactory));
                })
                .AddRazorOptions(options =>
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
