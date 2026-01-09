using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Converters;
using SuperHeroAPI.Data;
using SuperHeroAPI.Repositories.Implementations;
using SuperHeroAPI.Repositories.Interfaces;
using SuperHeroAPI.Services.Implementations;
using SuperHeroAPI.Services.Interfaces;

namespace SuperHeroAPI.Extensions
{
    public static class ServiceExtension
    {
        public static void AddCustomServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<ISuperheroService, SuperheroService>();
            services.AddScoped<ISuperheroRepository, SuperheroRepository>();
        }
        public static void AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                options.EnableSensitiveDataLogging();
                options.LogTo(log =>
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(log);
                    Console.ResetColor();
                },
                new[] { DbLoggerCategory.Database.Command.Name },
                LogLevel.Information);
            });
        }
        public static void AddNewtonsoftJsonConfiguration(this IServiceCollection services)
        {
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                options.SerializerSettings.Converters.Add(new StringEnumConverter());
            });
        }
        public static void AddCorsConfiguration(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("Cors", builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                           .AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });
        }

        public static void AddMemoryCacheConfiguration(this IServiceCollection services)
        {
            services.AddMemoryCache();
        }
    }
}
