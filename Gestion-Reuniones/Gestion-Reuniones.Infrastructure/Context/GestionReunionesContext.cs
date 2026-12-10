using Gestion_Reuniones.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Reuniones.Infrastructure.Context
{
    public class GestionReunionesContext : DbContext
    {
        public GestionReunionesContext(DbContextOptions<GestionReunionesContext> options) : base(options) { }

        public DbSet<Residente> Residentes => Set<Residente>();
        public DbSet<Reunion> Reuniones => Set<Reunion>();
        public DbSet<Acuerdo> Acuerdos => Set<Acuerdo>();
        public DbSet<Asistencia> Asistencias => Set<Asistencia>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Residente>(e =>
            {
                e.ToTable("Residentes");
                e.HasKey(x => x.Id);
                e.Property(x => x.NombreCompleto).HasMaxLength(150).IsRequired();
                e.Property(x => x.DocumentoIdentidad).HasMaxLength(30).IsRequired();
                e.Property(x => x.Correo).HasMaxLength(150).IsRequired();
                e.Property(x => x.UnidadVivienda).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Reunion>(e =>
            {
                e.ToTable("Reuniones");
                e.HasKey(x => x.Id);
                e.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
                e.Property(x => x.Lugar).HasMaxLength(150).IsRequired();
                e.Property(x => x.Estado).HasMaxLength(30).IsRequired();
            });

            modelBuilder.Entity<Acuerdo>(e =>
            {
                e.ToTable("Acuerdos");
                e.HasKey(x => x.Id);
                e.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
                e.Property(x => x.EstadoSeguimiento).HasMaxLength(30).IsRequired();

                e.HasOne<Reunion>()
                 .WithMany()
                 .HasForeignKey(x => x.ReunionId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<Residente>()
                 .WithMany(r => r.AcuerdosResponsable)
                 .HasForeignKey(x => x.ResidenteResponsableId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Asistencia>(e =>
            {
                e.ToTable("Asistencias");
                e.HasKey(x => x.Id);

                e.HasOne<Reunion>()
                 .WithMany()
                 .HasForeignKey(x => x.ReunionId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<Residente>()
                 .WithMany(r => r.Asistencias)
                 .HasForeignKey(x => x.ResidenteId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
