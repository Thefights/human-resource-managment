namespace GuestPresentationLayer.Extensions
{
    public static class SignalRExtension
    {
        public static IServiceCollection AddSignalRServices(this IServiceCollection services)
        {
            services.AddSignalR();
            return services;
        }

        public static WebApplication UseSignalRServices(this WebApplication app)
        {
            return app;
        }
    }
}
