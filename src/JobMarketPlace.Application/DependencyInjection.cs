using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JobMarketPlace.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IJobService, JobService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IJobOfferService, JobOfferService>();
            services.AddScoped<IContractorService, ContractorService>();

            return services;
        }
    }
}
