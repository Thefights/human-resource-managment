using DataAccessLayer.Implements.Base;
using DataAccessLayer.Interfaces.Base;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogicLayer.Extensions
{
    public static class RepositoryScopeExtension
    {
        public static IServiceCollection AddRepositoryScoped(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}
