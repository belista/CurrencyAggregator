using CurrencyAggregator.Persistence;
using CurrencyAggregator.UserService.Domain.Interfaces;
using CurrencyAggregator.UserService.Infrastructure.Repositories;
using CurrencyAggregator.UserService.Infrastructure.Security;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyAggregator.UserService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
            services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

            services.AddStackExchangeRedisCache(o => o.Configuration = configuration.GetConnectionString("Redis"));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<ITokenBlacklistService, RedisTokenBlacklistService>();

            return services;
        }
    }
}
