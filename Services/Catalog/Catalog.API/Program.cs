using Catalog.Application;
using Catalog.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Catalog.API
{
    public class Program
    {

        private static string? string_connectionstring;

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            //Add Swagger Services
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.RegisterServices();

            string_connectionstring = builder.Configuration.GetConnectionString("EStoreAdminConnection");

            //Create Object for Repository Class(BrandRepository) and Register it as an IOC

            builder.Services.AddDbContext<BrandRepository>(options =>
            {
                options.UseSqlServer(string_connectionstring);
            });

            builder.Services.AddDbContext<TypeRepository>(options =>
            {
                options.UseSqlServer(string_connectionstring);
            });

            builder.Services.AddDbContext<ProductRepository>(options =>
            {
                options.UseSqlServer(string_connectionstring);
            });

            var app = builder.Build();

            //Enable Swagger
            app.UseSwagger();
            app.UseSwaggerUI();

            //enable swagger as a default page
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

                //Make Swagger the default Page
                c.RoutePrefix = string.Empty;
            });

            app.UseRouting();


            app.MapControllers();

            app.Run();
        }
    }
}
