using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gestion_Reuniones.Infrastructure.Context
{
    public class GestionReunionesContextFactory : IDesignTimeDbContextFactory<GestionReunionesContext>
    {
        public GestionReunionesContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GestionReunionesContext>();
            optionsBuilder.UseSqlServer("Server=OWNER;Database=GestionReunionesDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new GestionReunionesContext(optionsBuilder.Options);
        }
    }
}
