using Microsoft.EntityFrameworkCore;
using RedisBasketApp.Web.Context;
using RedisBasketApp.Web.Entities;
using RedisBasketApp.Web.Services.Products;
using RedisBasketApp.Web.Settings;

namespace RedisBasketApp.Web.Extensions
{
    public static class ServiceRegistrations
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddIdentity<AppUser, AppRole>(config =>
            {
                config.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<AppDbContext>();

            services.Configure<RedisSettings>(
    configuration.GetSection(nameof(RedisSettings)));

            var redisSettings = configuration
                .GetSection(nameof(RedisSettings))
                .Get<RedisSettings>();

            services.AddSingleton<RedisService>(sp =>
            {
                var redis = new RedisService(redisSettings.Host, redisSettings.Port);
                redis.Connect();
                return redis;
            });

            services.AddScoped<IProductService, ProductService>();
        }
    }
}
