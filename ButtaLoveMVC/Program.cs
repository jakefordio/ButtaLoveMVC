using ButtaLoveMVC.Data;
using ButtaLoveMVC.Data.Contacts;
using ButtaLoveMVC.Models;
using ButtaLoveMVC.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ButtaLoveMVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            //get the environment variable loader ready
            var envPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", ".smoogle");
            if (!File.Exists(envPath))
            {
                //fallback for different execution environments
                envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", ".smoogle");
            }
            //load the key value pairs from our .env file
            DotEnv.Load(envPath);

            //get the builder ready
            WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);

            //add Environment Variables from .env file
            builder.Configuration.AddEnvironmentVariables().Build();

            //get the db connection string for entity
            string? connStr = builder.Configuration["DATABASE_XSTRING"];
            if (string.IsNullOrEmpty(connStr)) throw new Exception("Connection string is null. Check the path: " + envPath);

            //add DbContext/Entity
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(connStr);
            });

            //Add Identity with AppUser and IdentityRole
            builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedAccount = true;
                options.SignIn.RequireConfirmedEmail = true;
            }).AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            //Add Antiforgery service
            string? antiForgeryHeaderName = builder.Configuration["ANTIFORGERY_HEADER"];
            builder.Services.AddAntiforgery(options => options.HeaderName = antiForgeryHeaderName);

            //Adding default MVC services
            builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation(); //for mvc razor views


            //Recognize all lowercase http request routes
            builder.Services.Configure<RouteOptions>(options =>
            {
                options.LowercaseUrls = true;
                options.LowercaseQueryStrings = true;
            });

            //Optionally used custom classes that persist data across each build
            builder.Services.Configure<Client>(builder.Configuration.GetSection(nameof(Client)));
            builder.Services.Configure<Developer>(builder.Configuration.GetSection(nameof(Developer)));
            builder.Services.Configure<SMTP>(builder.Configuration.GetSection(nameof(SMTP)));

            //Add DbInitializer Service
            builder.Services.AddScoped<DbInitializer>();
            var app = builder.Build();

            //Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                //The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseStaticFiles();
            app.UseDefaultFiles();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            using (var scope = app.Services.CreateScope())
            {
                var dbInit = scope.ServiceProvider.GetRequiredService<DbInitializer>();
                await dbInit.SeedData();
            }
            app.Run();
        }
    }
}
