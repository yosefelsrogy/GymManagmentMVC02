
using GymManagmentMVC02.DataSeading;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Profiles;
using GymManagmentMVC02.Repositories.Implemintations;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Implementation;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentMVC02
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region DI 
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
                                {
                                    config.User.RequireUniqueEmail = true;
                                    config.Password.RequiredLength = 8;
                                    config.Lockout.MaxFailedAccessAttempts = 5;
                                    config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);//default 5m
                                 }
                             )
                               .AddEntityFrameworkStores<GymDbContext>().AddDefaultTokenProviders();

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IplanRepo, PlanRepo>();
            builder.Services.AddScoped<IMemberShipRepo, MemberShipRepo>();
            builder.Services.AddScoped<IMemberRepo, MemberRepo>();
            builder.Services.AddScoped<ITrainerRepo, TrainerRepo>();
            builder.Services.AddScoped<ISessionRepo, SessionRepo>();
            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));

            builder.Services.AddScoped<IplanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();          
            builder.Services.AddScoped<IAnalyticalService, AnalyticalService>();   
            builder.Services.AddScoped<IMailService, MailService>();   
            
            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile (new MappingProfile());
             });
            #endregion
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            await app.MigrateSeeding();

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
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
