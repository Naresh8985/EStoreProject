using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Basket.Application
{
    public static class Dependencies
    {
        public static IServiceCollection
            RegisterBasketServices(this IServiceCollection services)
        {
            services.AddMediatR(Config =>
            {
                Config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });

            return services;
        }
    }
}
