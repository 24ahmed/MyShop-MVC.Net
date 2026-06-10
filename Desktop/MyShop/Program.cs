using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using MyShopDataAccess.Data;
using MyShopDataAccess.Implementation;
using MyShopEntities.Models;
using MyShopEntities.Repository;
using MyShopUtilities;
namespace MyShop
{

    namespace myShop.web
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add services to the container.
                builder.Services.AddControllersWithViews();
                builder.Services.AddRazorPages();
                builder.Services.AddDbContext<ApplicationDBContext>(options =>
                {
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString("DefaultConnection"));
                });

                builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddDefaultTokenProviders()
                    .AddEntityFrameworkStores<ApplicationDBContext>();

                builder.Services.AddSingleton<IEmailSender, EmailSender>();

                builder.Services.AddScoped<IUnitofWork , UnitOfWork>();

                var app = builder.Build();

                // Configure the HTTP request pipeline.
                if (!app.Environment.IsDevelopment())
                {
                    app.UseExceptionHandler("/Home/Error");
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                app.UseRouting();

                app.UseAuthorization();
                app.MapRazorPages();
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{area=Admin}/{controller=Home}/{action=Index}/{id?}");
                app.MapControllerRoute(
                   name: "Customer",
                   pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

                app.Run();
            }
        }
    }
}

