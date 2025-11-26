using Contabilidad.Core.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Contabilidad.Infraestructura.Data
{
    public class ContabilidadDbContext : DbContext
    {
        public ContabilidadDbContext(DbContextOptions<ContabilidadDbContext> options)
            : base(options)
        {
        }


        public DbSet<Log> Logs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Log>(entity =>
            {
                entity.ToTable("Logs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Fecha)
                      .IsRequired();

                entity.Property(e => e.Mensaje)
                      .HasMaxLength(500)
                      .IsRequired();

                entity.Property(e => e.Detalle)
                      .HasColumnType("text");
            });
        }
    }
}
