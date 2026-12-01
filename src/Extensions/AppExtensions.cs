using Microsoft.EntityFrameworkCore;
using TestesFOILMinimalApi.Data;

namespace TestesFOILMinimalApi.Extensions
{
    public static class AppExtensions
    {
        public static void UseArchitectures(this WebApplication app)
        {
            // Aplica as migrations pendentes ao subir (desligável com APPLY_MIGRATIONS=false).
            var aplicar = Environment.GetEnvironmentVariable("APPLY_MIGRATIONS");
            if (!string.Equals(aplicar, "false", StringComparison.OrdinalIgnoreCase))
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();
            }
        }
    }
}
