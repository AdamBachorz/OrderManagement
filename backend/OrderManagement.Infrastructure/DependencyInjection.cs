using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Abstractions.Generators;
using OrderManagement.Infrastructure.Persistence.Generators;
using OrderManagement.Persistence;

namespace OrderManagement.Infrastructure
{
    public static class DependencyInjection
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddInfrastructure(string connectionString)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

                services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
                services.AddScoped<ISequenceGenerator, PostgresSequenceGenerator>();
                services.AddScoped<IOrderNumberGenerator, PostgresOrderNumberGenerator>();

                return services;
            }
        }
        
    }
}
