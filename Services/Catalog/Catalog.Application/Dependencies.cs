using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Catalog.Application
{
    public static class Dependencies
    {
        public static IServiceCollection
            RegisterServices(this IServiceCollection services)
        {
            services.AddMediatR(Config =>
            {
                Config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });

            return services;
        }
    }
}