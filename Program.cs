using AggregateApi.Application.Implementation;
using AggregateApi.Application.Interfaces;
using Microsoft.OpenApi.Models;
using static System.Net.WebRequestMethods;

namespace AggregateApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient();
            builder.Services.AddHttpClient("Web_Api_Client", config =>
            {
                var url = "http://api.weatherapi.com/v1/current.json?key=efb1e101a69f4fc4b93132147251101";
                config.BaseAddress = new Uri(url);
            });

            builder.Services.AddScoped<ICacheService, CacheService>();
            builder.Services.AddScoped<IApiService, ApiService>();
            builder.Services.AddScoped<IAggregateService, AggregateService>();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
                options.EnableAnnotations();  // Enable the Swagger annotations
            });
            var app = builder.Build();
            app.UseSwagger();  // Generate Swagger JSON

            app.UseSwaggerUI(c =>  // Use Swagger UI
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                c.RoutePrefix = string.Empty;  // Optional: Set Swagger UI to appear at the root
            });
            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();
           
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
