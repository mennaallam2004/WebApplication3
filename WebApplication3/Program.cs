using WebApplication3.Repository.Classes;
using WebApplication3.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Contexts;
using WebApplication3.Entities;
using WebApplication3.Services.Classes;
using WebApplication3.Services.Interfaces;
using WebApplication3.Profiles;


namespace WebApplication3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            #region services
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });
            #endregion

            var app = builder.Build();

            #region add plans
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                if (!db.Plans.Any())
                {
                    db.Plans.AddRange(
                        new Plan { Name = "Monthly Plan", Description = "Full gym access for 30 days", DurationDays = 30, Price = 500, IsActive = true },
                        new Plan { Name = "Quarterly Plan", Description = "Full gym access for 90 days", DurationDays = 90, Price = 1350, IsActive = true },
                        new Plan { Name = "Annual Plan", Description = "Full gym access for 365 days", DurationDays = 365, Price = 4500, IsActive = true }
                    );
                    db.SaveChanges();
                }
            }
            #endregion

            app.UseStaticFiles();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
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
}