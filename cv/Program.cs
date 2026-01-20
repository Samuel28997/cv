using cv.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace cv
{
    public class Program 
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Korrekt implementering av AddDbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseLazyLoadingProxies()
                       .UseSqlServer(builder.Configuration.GetConnectionString("Classes"))); // Fixade metoden GetConnectionString
            
            builder.Services.AddIdentity<User, IdentityRole<int>>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/User/Login";  // This overrides the default /Account/Login path used by Identity
                options.AccessDeniedPath = "/User/AccessDenied"; // Custom access denied path
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Cookie expiration time
                options.SlidingExpiration = true; // Sliding expiration refreshes cookie validity on activity

            });

            builder.Services.AddScoped<DatabaseConditionFilter>();

            // Register the action filter globally
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.AddService<DatabaseConditionFilter>();
            });

            builder.Services.AddAuthorization();


            // Create services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<ProjectService>();
            builder.Services.AddScoped<CVService>();
            builder.Services.AddScoped<MessageService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
