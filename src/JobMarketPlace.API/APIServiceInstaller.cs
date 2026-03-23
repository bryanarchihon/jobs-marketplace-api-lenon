using JobMarketPlace.API.Authentication;

namespace JobMarketPlace.API
{
    public static class APIServiceInstaller
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddSingleton<InMemoryUserStore>();

            return services;
        }
    }
}
