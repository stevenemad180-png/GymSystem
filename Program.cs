using gym.Models.config;
using gym.profiles;
using gym.Repositories.Classes;
using gym.Repositories.Interfaces;
using gym.Servies.classes;
using gym.Servies.interfaces;
using Microsoft.EntityFrameworkCore;

namespace gym
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<ImemberRepository, MemberRepository>();
            builder.Services.AddScoped<IplanServies, PlanServies>();
            builder.Services.AddScoped<IMemberServiecs, MemberServices>();
            builder.Services.AddAutoMapper(o => o.AddProfile<MappingProfile>());
       

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();

            builder.Services.AddDbContext<GymdbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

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
}