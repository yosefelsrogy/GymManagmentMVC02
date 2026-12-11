using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Profiles;
using GymManagmentMVC02.Repositories.Implemintations;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Implementation;
using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentMVC02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region DI 
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IplanRepo, PlanRepo>();
            builder.Services.AddScoped<IMemberShipRepo, MemberShipRepo>();
            builder.Services.AddScoped<IplanService, PlanService>();
            builder.Services.AddScoped<IMemberRepo, MemberRepo>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ITrainerRepo, TrainerRepo>();
            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile (new MappingProfile());
             });
            #endregion
            // Add services to the container.
            builder.Services.AddControllersWithViews();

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
                pattern: "{controller=Plan}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
