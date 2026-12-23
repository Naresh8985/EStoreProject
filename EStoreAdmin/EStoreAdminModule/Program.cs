using EStoreModel.ServiceContracts;
using EStoreRepository;
using EStoreService;
using Microsoft.EntityFrameworkCore;

public class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        builder.Services.AddControllersWithViews();

        //This will help us to create an Object
        //Inversion of Control, dynamically we are creating object 
        //by registering in builder.ServiceCollection
        builder.Services.Add(new ServiceDescriptor(
            typeof(IBrandService),
            typeof(BrandService),
            ServiceLifetime.Transient));

        builder.Services.Add(new ServiceDescriptor(
            typeof(ITypeService),
            typeof(TypeService),
            ServiceLifetime.Transient));

        builder.Services.Add(new ServiceDescriptor(
            typeof(IProductService),
            typeof(ProductService),
            ServiceLifetime.Transient));

        builder.Services.Add(new ServiceDescriptor(
            typeof(IAzureBlobService),
            typeof(AzureBlobService),
            ServiceLifetime.Transient));


#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
        string connectionstring = builder.Configuration.GetConnectionString("EStoreAdmin");
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

        builder.Services.AddDbContext<BrandRepository>(options =>
        {
            options.UseSqlServer(connectionstring);
        });

        builder.Services.AddDbContext<TypeRepository>(options =>
        {
            options.UseSqlServer(connectionstring);
        });

        builder.Services.AddDbContext<ProductRepository>(options =>
        {
            options.UseSqlServer(connectionstring);
        });

        var app = builder.Build();

        app.UseStaticFiles();

        app.UseRouting();

        app.MapControllers();


        app.Run();
    }
}