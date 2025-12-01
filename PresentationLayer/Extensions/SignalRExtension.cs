using PresentationLayer.Hubs;
using System.Text.Json.Serialization;

namespace PresentationLayer.Extensions
{
    public static class SignalRExtension
    {
        public static IServiceCollection AddSignalRServices(this IServiceCollection services)
        {
            services.AddSignalR().AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
            });
            return services;
        }

        public static WebApplication UseSignalRServices(this WebApplication app)
        {
            app.MapHub<ChatHub>("/ChatHub");
            return app;
        }
    }
}
