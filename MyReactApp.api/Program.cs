using Microsoft.EntityFrameworkCore;
using MyReactApp.api.DBContext;
using MyReactApp.api.Services;

namespace MyReactApp.api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<CityInfoContext>(dbContextOptions =>
            dbContextOptions.UseSqlServer(
            builder.Configuration["ConnectionStrings:CityInfoDBConnectionString"]
            ?? throw new InvalidOperationException()));

            builder.Services.AddScoped<ICityInfoRepository, CityInfoRepository>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            //the below command to tackle with coonection reslience and execution startegies

            //builder.Services.AddDbContext<CityInfoContext>(dbContextOptions =>
            //dbContextOptions.UseSqlServer(
            //builder.Configuration["ConnectionStrings:CityInfoDBConnectionString"],
            //SqlServerOptions => SqlServerOptions.EnableRetryOnFailure(
            //   maxRetryCount: 5,
            //   maxRetryDelay: TimeSpan.FromSeconds(30),
            //   errorNumbersToAdd: null)));

            builder.Services.AddAutoMapper(config => { },
            AppDomain.CurrentDomain.GetAssemblies());           


            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
