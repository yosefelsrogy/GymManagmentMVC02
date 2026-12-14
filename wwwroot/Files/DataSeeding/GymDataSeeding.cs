using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace GymManagmentMVC02.wwwroot.Files.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task Seedasync(GymDbContext context, string folderPath, CancellationToken cancellationToken)
        {
            if (!await context.Plans.AnyAsync(cancellationToken))
            {
            try
              {
                var plans = LoadDataFromJsonFile<Plans>("plans.json", folderPath);
                context.AddRange(plans);
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred during data seeding: {ex.Message}");
                throw;
            }
            }


        }
        public static IEnumerable<T>LoadDataFromJsonFile<T>(string FileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, FileName);
            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File '{filePath}' not found.");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData, options) ?? [];
        }
    }
}
