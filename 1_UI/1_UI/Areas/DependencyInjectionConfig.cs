using _2_SERVICES.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace _1_UI.Areas
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddAreaServices(this IServiceCollection services)
        {
            // Register area-specific services here
            // services.AddTransient<IAreaService, AreaServiceImplementation>();


            return services;
        }

        public static IServiceCollection ConfigureAreaOptions(this IServiceCollection services, IConfigurationManager configurationManager)
        {
            services.Configure<GeneralConfigs>(configurationManager.GetRequiredSection("GeneralConfigs"));

            return services;
        }
    }
}
