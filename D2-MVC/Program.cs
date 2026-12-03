using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexusERP_D2.Authorization;
using NexusERP_D2.Data;
using NexusERP_D2.Models;
using NexusERP_D2.Repositories;
using Microsoft.Extensions.Caching.Memory;
namespace NexusERP_D2
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Database
            var connectionString =
                builder.Configuration.GetConnectionString(
                    "DefaultConnection");

            builder.Services.AddDbContext<ApplicationDbContext>(
                options =>
                    options.UseSqlServer(connectionString));

            // Generic Repository Pattern
            builder.Services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));
            //
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            //
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            //
            builder.Services.AddScoped<ADOConnectedRepository>();
            //
            builder.Services.AddScoped<ADODisconnectedRepository>();
            //
            builder.Services.AddScoped<IClientRepository, ClientRepository>();
            builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
            //
            builder.Services.AddScoped<IDapperEmployeeRepository, DapperEmployeeRepository>();
            //
            builder.Services.AddScoped<SQLInjectionDemoRepository>();
            //
            builder.Services.AddScoped<IProjectTaskRepository, ProjectTaskRepository>();

            // MVC
            builder.Services.AddControllersWithViews();

            // SignalR
            builder.Services.AddSignalR();
            //
            // In-Memory Cache
            builder.Services.AddMemoryCache();
            ////
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("ManageEmployeesPolicy", policy =>
                {
                    policy.RequireClaim("Permission", "ManageEmployees");
                });

                options.AddPolicy("EmployeeAccessPolicy", policy =>
                {
                    policy.AddRequirements(new EmployeeAccessRequirement());
                });
            });

            builder.Services.AddSingleton<
                IAuthorizationHandler,
                EmployeeAccessHandler>();
            
            
            // Session support
            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            // Identity
            builder.Services
                .AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;

                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan =
                        TimeSpan.FromMinutes(5);
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            builder.Services.AddRazorPages();

            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                await IdentitySeeder.SeedAsync(
                    scope.ServiceProvider,
                    app.Configuration);
            }


            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            //
            app.MapHub<NexusERP_D2.Hubs.NotificationHub>("/notificationHub");
            app.MapHub<NexusERP_D2.Hubs.TaskHub>("/taskHub");
            app.MapRazorPages();

            await app.RunAsync();
        }
    }
}
