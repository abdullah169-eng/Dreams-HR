using Dreams.HR.BLL;
using Dreams.HR.BLL.Interfaces;
using Dreams.HR.BLL.Repositories;
using Dreams.HR.DAL.Data;
using Dreams.HR.DAL.Data.Contexts;
using Dreams.HR.DAL.Model;
using Dreams.HR.PL.Mapping.EmployeeMap;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Dreams.HR.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // ***(MyComment)*** Add Context [Dependency Injection] and ConnectionString
            builder.Services.AddDbContext<AppDbContext>(options => {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // ***(MyComment)*** Add AutoMapper [Dependency Injection]
            builder.Services.AddAutoMapper(config => { }, Assembly.GetExecutingAssembly());

            // ***(MyComment)*** Add Identity [Dependency Injection]
            builder.Services.AddIdentity<ApplicationUser,IdentityRole>().AddEntityFrameworkStores<AppDbContext>();

            // ***(MyComment)*** Add [Dependency Injection]
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ***(MyComment)*** Edit Cookies Configurations 
            builder.Services.ConfigureApplicationCookie(config=>{
                config.LoginPath = "/Account/Index";
            });

            var app = builder.Build();

            // ***(MyComment)*** Create and Update DB
            using var Scope = app.Services.CreateScope();
            var Services = Scope.ServiceProvider;
            var Context = Services.GetService<AppDbContext>();
            var LoggerFactory = Services.GetService<ILoggerFactory>();
            try
            {
                await Context.Database.MigrateAsync();
                await AppDbSeed.SeedAsync(Context);
            }
            catch (Exception ex)
            {
                var Logger = LoggerFactory.CreateLogger<Program>();
                Logger.LogError(ex, "There are Problems during Apply Migrations");
            }


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
