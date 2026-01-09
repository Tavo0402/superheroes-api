
using SuperHeroAPI.Data;
using SuperHeroAPI.Extensions;
using SuperHeroAPI.Middleware;
using Microsoft.Extensions.FileProviders;

namespace SuperHeroAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDatabaseConfiguration(builder.Configuration);
            builder.Services.AddNewtonsoftJsonConfiguration();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddCustomServices();
            builder.Services.AddCorsConfiguration();
            builder.Services.AddMemoryCacheConfiguration();

            var app = builder.Build();
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx => {
                    ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=604800");
                },
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(builder.Environment.ContentRootPath, "wwwroot/images")),
                RequestPath = "/images"
            });

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Your API V1");
                    options.DefaultModelsExpandDepth(-1);
                });
                app.UseHttpsRedirection();
            }
           
            app.UseCors("Cors");
            app.UseAuthorization();
            app.MapControllers();
            app.UseMiddleware<ErrorHandlerMiddleware>();

            DbSeeder.Seed(app);
            app.Urls.Add("http://0.0.0.0:5009");
            app.Run();
        }
    }
}
