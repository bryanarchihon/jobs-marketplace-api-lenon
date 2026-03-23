using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;
using JobMarketPlace.Infrastructure.Caching;
using JobMarketPlace.Infrastructure.Persistence;
using JobMarketPlace.Infrastructure.Persistence.EntityFramework;
using JobMarketPlace.Infrastructure.Persistence.InMemory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace JobMarketPlace.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            bool.TryParse(configuration["PersistenceSettings:UseInMemory"], out bool useInMemory);
            int.TryParse(configuration["CacheSettings:Capacity"], out int cacheCapacity);
            if (cacheCapacity <= 0) cacheCapacity = 10_000;

            if (useInMemory)
            {
                // Register in-memory repositories as singletons (they own their ConcurrentDictionary state)
                services.AddSingleton<InMemoryCustomerRepository>();
                services.AddSingleton<InMemoryContractorRepository>();
                services.AddSingleton<IJobRepository, InMemoryJobRepository>();
                services.AddSingleton<IJobOfferRepository, InMemoryJobOfferRepository>();

                // Wrap with cached decorators
                services.AddSingleton<ICache<Guid, Customer>>(_ => new LruCache<Guid, Customer>(cacheCapacity));
                services.AddSingleton<ICache<Guid, Contractor>>(_ => new LruCache<Guid, Contractor>(cacheCapacity));

                services.AddSingleton<ICustomerRepository>(sp =>
                            new CachedCustomerRepository(
                                sp.GetRequiredService<InMemoryCustomerRepository>(),
                                sp.GetRequiredService<ICache<Guid, Customer>>()));

                services.AddSingleton<IContractorRepository>(sp =>
                            new CachedContractorRepository(
                                sp.GetRequiredService<InMemoryContractorRepository>(),
                                sp.GetRequiredService<ICache<Guid, Contractor>>()));

                services.AddTransient<DataSeeder>();
            }
            else
            {
                // Register EF Core with PostgreSQL
                services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
            }

            return services;
        }
    }
}
