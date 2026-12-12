using GymManagmentSystem.Contexts;
using GymManagmentSystem.Repositories;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

public partial class Program
{
    //private static object Main(string[] args)
    //{
    //    return Main(args, builder);
    //}

    private static object Main(string[] args, WebApplicationBuilder builder1)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container[DI].
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        }
        );
        builder.Services.AddScoped<IPlanRepository, PlanRepository>();

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();


        app.Run();
    }
}