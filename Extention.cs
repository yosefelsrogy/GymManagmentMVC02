using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.wwwroot.Files.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentMVC02
{
    public static class Extention
    {
        public static async Task <WebApplication> MigrateSeeding(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            if ((await context.Database.GetPendingMigrationsAsync()).Any())
            {
                await context.Database.MigrateAsync();
            }
            var folderPath = Path.Combine(app.Environment.WebRootPath, "Files", "DataSeeding");
            await GymDataSeeding.Seedasync(context, folderPath, CancellationToken.None);
            return app;
        }
    }
}
